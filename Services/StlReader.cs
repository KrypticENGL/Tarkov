using System;
using System.IO;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Tarkov.Services
{
    public class StlReader
    {
        public Model3DGroup Read(string filePath)
        {
            using (var stream = File.OpenRead(filePath))
            {
                return Read(stream);
            }
        }

        public Model3DGroup Read(Stream stream)
        {
            var mesh = ReadMesh(stream);
            var material = new MaterialGroup
            {
                Children =
                {
                    new DiffuseMaterial(new SolidColorBrush(Colors.LightSteelBlue)),
                    new SpecularMaterial(new SolidColorBrush(Colors.White), 80)
                }
            };

            var model = new GeometryModel3D(mesh, material) { BackMaterial = material };
            return new Model3DGroup { Children = { model } };
        }

        public MeshGeometry3D ReadMesh(Stream stream)
        {
            // Detect if binary or ASCII
            byte[] header = new byte[80];
            int read = stream.Read(header, 0, 80);
            
            string headerStr = Encoding.ASCII.GetString(header).TrimStart();
            stream.Position = 0;

            if (headerStr.StartsWith("solid", StringComparison.OrdinalIgnoreCase) && IsAsciiStl(stream))
            {
                stream.Position = 0;
                return ReadAsciiStl(stream);
            }
            else
            {
                stream.Position = 0;
                return ReadBinaryStl(stream);
            }
        }

        private bool IsAsciiStl(Stream stream)
        {
            using (var reader = new StreamReader(stream, Encoding.ASCII, true, 1024, leaveOpen: true))
            {
                string? line;
                int count = 0;
                while ((line = reader.ReadLine()) != null && count < 20)
                {
                    if (line.Contains("facet") || line.Contains("endsolid"))
                        return true;
                    count++;
                }
            }
            return false;
        }

        private MeshGeometry3D ReadAsciiStl(Stream stream)
        {
            var mesh = new MeshGeometry3D();
            using (var reader = new StreamReader(stream, Encoding.ASCII))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    line = line.Trim();
                    if (line.StartsWith("vertex", StringComparison.OrdinalIgnoreCase))
                    {
                        var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 4 &&
                            double.TryParse(parts[1], out double x) &&
                            double.TryParse(parts[2], out double y) &&
                            double.TryParse(parts[3], out double z))
                        {
                            mesh.Positions.Add(new Point3D(x, y, z));
                            mesh.TriangleIndices.Add(mesh.Positions.Count - 1);
                        }
                    }
                }
            }
            return mesh;
        }

        private MeshGeometry3D ReadBinaryStl(Stream stream)
        {
            var mesh = new MeshGeometry3D();
            using (var reader = new BinaryReader(stream, Encoding.ASCII, leaveOpen: true))
            {
                byte[] header = reader.ReadBytes(80);
                uint facetCount = reader.ReadUInt32();

                for (uint i = 0; i < facetCount; i++)
                {
                    // Read Normal (3 floats)
                    float nx = reader.ReadSingle();
                    float ny = reader.ReadSingle();
                    float nz = reader.ReadSingle();

                    // Read 3 Vertices (9 floats)
                    for (int v = 0; v < 3; v++)
                    {
                        float vx = reader.ReadSingle();
                        float vy = reader.ReadSingle();
                        float vz = reader.ReadSingle();
                        mesh.Positions.Add(new Point3D(vx, vy, vz));
                        mesh.TriangleIndices.Add(mesh.Positions.Count - 1);
                    }

                    // Attribute byte count (2 bytes)
                    reader.ReadUInt16();
                }
            }
            return mesh;
        }
    }
}
