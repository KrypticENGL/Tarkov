using System;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using HelixToolkit.Wpf;

namespace Tarkov.Services
{
    public class ModelInfo
    {
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FileFormat { get; set; } = string.Empty;
        public long FileSizeBytes { get; set; }
        public int VertexCount { get; set; }
        public int TriangleCount { get; set; }
        public int MeshCount { get; set; }
        public Rect3D BoundingBox { get; set; }
        public Vector3D Size => new Vector3D(BoundingBox.SizeX, BoundingBox.SizeY, BoundingBox.SizeZ);
        public Point3D Center => new Point3D(
            BoundingBox.X + BoundingBox.SizeX / 2.0,
            BoundingBox.Y + BoundingBox.SizeY / 2.0,
            BoundingBox.Z + BoundingBox.SizeZ / 2.0);
    }

    public class ModelLoaderService
    {
        private readonly StlReader _stlReader = new StlReader();

        public (Model3DGroup? model, ModelInfo info) LoadModel(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("3D model file not found", filePath);

            var fileInfo = new FileInfo(filePath);
            string ext = fileInfo.Extension.ToLowerInvariant();

            Model3DGroup? loadedGroup = null;

            switch (ext)
            {
                case ".obj":
                    var objReader = new ObjReader();
                    loadedGroup = objReader.Read(filePath);
                    break;

                case ".stl":
                    loadedGroup = _stlReader.Read(filePath);
                    break;

                case ".3ds":
                    var studioReader = new StudioReader();
                    loadedGroup = studioReader.Read(filePath);
                    break;

                case ".off":
                    var offReader = new OffReader();
                    loadedGroup = offReader.Read(filePath);
                    break;

                default:
                    try
                    {
                        var fallbackObj = new ObjReader();
                        loadedGroup = fallbackObj.Read(filePath);
                    }
                    catch
                    {
                        loadedGroup = _stlReader.Read(filePath);
                    }
                    break;
            }

            if (loadedGroup == null)
            {
                throw new InvalidOperationException($"Failed to parse 3D model: {fileInfo.Name}");
            }

            var info = ExtractModelInfo(filePath, fileInfo, loadedGroup);
            return (loadedGroup, info);
        }

        public ModelInfo ExtractModelInfo(string filePath, FileInfo fileInfo, Model3DGroup group)
        {
            var info = new ModelInfo
            {
                FilePath = filePath,
                FileName = fileInfo.Name,
                FileFormat = fileInfo.Extension.TrimStart('.').ToUpperInvariant(),
                FileSizeBytes = fileInfo.Exists ? fileInfo.Length : 0,
                BoundingBox = group.Bounds
            };

            int vertices = 0;
            int triangles = 0;
            int meshes = 0;

            TraverseModel(group, geometry =>
            {
                if (geometry.Geometry is MeshGeometry3D mesh)
                {
                    meshes++;
                    if (mesh.Positions != null)
                        vertices += mesh.Positions.Count;
                    if (mesh.TriangleIndices != null)
                        triangles += mesh.TriangleIndices.Count / 3;
                }
            });

            info.VertexCount = vertices;
            info.TriangleCount = triangles;
            info.MeshCount = meshes;

            return info;
        }

        public void ApplyMaterial(Model3DGroup group, Color diffuseColor, Color specularColor, double opacity)
        {
            var brush = new SolidColorBrush(diffuseColor) { Opacity = opacity };
            var specularBrush = new SolidColorBrush(specularColor);

            var materialGroup = new MaterialGroup();
            materialGroup.Children.Add(new DiffuseMaterial(brush));
            materialGroup.Children.Add(new SpecularMaterial(specularBrush, 80));

            TraverseModel(group, model =>
            {
                model.Material = materialGroup;
                model.BackMaterial = materialGroup;
            });
        }

        public void CenterAndScaleToOrigin(Model3DGroup group, double targetSize = 5.0)
        {
            var bounds = group.Bounds;
            if (bounds.IsEmpty || (bounds.SizeX == 0 && bounds.SizeY == 0 && bounds.SizeZ == 0))
                return;

            double maxDim = Math.Max(bounds.SizeX, Math.Max(bounds.SizeY, bounds.SizeZ));
            if (maxDim <= 0) return;

            double scale = targetSize / maxDim;
            double centerX = bounds.X + bounds.SizeX / 2.0;
            double centerY = bounds.Y + bounds.SizeY / 2.0;
            double centerZ = bounds.Z + bounds.SizeZ / 2.0;

            var transformGroup = new Transform3DGroup();
            transformGroup.Children.Add(new TranslateTransform3D(-centerX, -centerY, -centerZ));
            transformGroup.Children.Add(new ScaleTransform3D(scale, scale, scale));

            group.Transform = transformGroup;
        }

        private void TraverseModel(Model3DGroup group, Action<GeometryModel3D> action)
        {
            foreach (var child in group.Children)
            {
                if (child is GeometryModel3D geom)
                {
                    action(geom);
                }
                else if (child is Model3DGroup subGroup)
                {
                    TraverseModel(subGroup, action);
                }
            }
        }
    }
}
