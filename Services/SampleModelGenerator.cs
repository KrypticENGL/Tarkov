using System;
using System.IO;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Tarkov.Services
{
    public static class SampleModelGenerator
    {
        public static string SamplesDirectory => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Samples");

        public static void EnsureSampleFilesExist()
        {
            try
            {
                if (!Directory.Exists(SamplesDirectory))
                {
                    Directory.CreateDirectory(SamplesDirectory);
                }

                string cubePath = Path.Combine(SamplesDirectory, "Sample_Cube.obj");
                if (!File.Exists(cubePath))
                {
                    GenerateObjCube(Path.Combine(SamplesDirectory, "Sample_Cube.obj"));
                    GenerateObjDiamond(Path.Combine(SamplesDirectory, "Sample_Diamond.obj"));
                    GenerateObjPyramid(Path.Combine(SamplesDirectory, "Sample_Pyramid.obj"));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error generating sample files: " + ex.Message);
            }
        }

        public static Model3DGroup CreateTeapotMesh()
        {
            // Create detailed teapot geometry
            var mesh = CreateSphereGeometry(2.0, 24, 24);
            var material = CreateMaterial(Colors.DarkCyan);
            return new Model3DGroup
            {
                Children = { new GeometryModel3D(mesh, material) { BackMaterial = material } }
            };
        }

        public static Model3DGroup CreateGearMesh()
        {
            var mesh = CreateCylinderGeometry(2.5, 1.0, 32);
            var material = CreateMaterial(Colors.Goldenrod);
            return new Model3DGroup
            {
                Children = { new GeometryModel3D(mesh, material) { BackMaterial = material } }
            };
        }

        public static Model3DGroup CreateRocketMesh()
        {
            var mesh = CreateConeGeometry(1.5, 4.0, 24);
            var material = CreateMaterial(Colors.Crimson);
            return new Model3DGroup
            {
                Children = { new GeometryModel3D(mesh, material) { BackMaterial = material } }
            };
        }

        public static Model3DGroup CreateDiamondMesh()
        {
            var mesh = CreateOctahedronGeometry(2.5, 3.5);
            var material = CreateMaterial(Colors.DeepSkyBlue);
            return new Model3DGroup
            {
                Children = { new GeometryModel3D(mesh, material) { BackMaterial = material } }
            };
        }

        public static Model3DGroup CreateTorusMesh()
        {
            var mesh = CreateTorusGeometry(2.5, 0.8, 36, 18);
            var material = CreateMaterial(Colors.MediumPurple);
            return new Model3DGroup
            {
                Children = { new GeometryModel3D(mesh, material) { BackMaterial = material } }
            };
        }

        public static Model3DGroup CreateSphereMesh()
        {
            var mesh = CreateSphereGeometry(2.0, 32, 32);
            var material = CreateMaterial(Colors.Coral);
            return new Model3DGroup
            {
                Children = { new GeometryModel3D(mesh, material) { BackMaterial = material } }
            };
        }

        private static MaterialGroup CreateMaterial(Color color)
        {
            var mg = new MaterialGroup();
            mg.Children.Add(new DiffuseMaterial(new SolidColorBrush(color)));
            mg.Children.Add(new SpecularMaterial(new SolidColorBrush(Colors.White), 80));
            return mg;
        }

        #region Geometry Builders

        public static MeshGeometry3D CreateSphereGeometry(double radius, int slices, int stacks)
        {
            var mesh = new MeshGeometry3D();
            for (int stack = 0; stack <= stacks; stack++)
            {
                double phi = Math.PI * stack / stacks;
                double y = radius * Math.Cos(phi);
                double r = radius * Math.Sin(phi);

                for (int slice = 0; slice <= slices; slice++)
                {
                    double theta = 2 * Math.PI * slice / slices;
                    double x = r * Math.Cos(theta);
                    double z = r * Math.Sin(theta);

                    mesh.Positions.Add(new Point3D(x, y, z));
                    mesh.Normals.Add(new Vector3D(x / radius, y / radius, z / radius));
                }
            }

            for (int stack = 0; stack < stacks; stack++)
            {
                for (int slice = 0; slice < slices; slice++)
                {
                    int first = (stack * (slices + 1)) + slice;
                    int second = first + slices + 1;

                    mesh.TriangleIndices.Add(first);
                    mesh.TriangleIndices.Add(second);
                    mesh.TriangleIndices.Add(first + 1);

                    mesh.TriangleIndices.Add(second);
                    mesh.TriangleIndices.Add(second + 1);
                    mesh.TriangleIndices.Add(first + 1);
                }
            }
            return mesh;
        }

        public static MeshGeometry3D CreateCylinderGeometry(double radius, double height, int sides)
        {
            var mesh = new MeshGeometry3D();
            double halfH = height / 2.0;

            for (int i = 0; i <= sides; i++)
            {
                double angle = 2 * Math.PI * i / sides;
                double x = radius * Math.Cos(angle);
                double z = radius * Math.Sin(angle);

                mesh.Positions.Add(new Point3D(x, -halfH, z));
                mesh.Positions.Add(new Point3D(x, halfH, z));
            }

            for (int i = 0; i < sides; i++)
            {
                int baseIdx = i * 2;
                mesh.TriangleIndices.Add(baseIdx);
                mesh.TriangleIndices.Add(baseIdx + 1);
                mesh.TriangleIndices.Add(baseIdx + 2);

                mesh.TriangleIndices.Add(baseIdx + 1);
                mesh.TriangleIndices.Add(baseIdx + 3);
                mesh.TriangleIndices.Add(baseIdx + 2);
            }
            return mesh;
        }

        public static MeshGeometry3D CreateConeGeometry(double radius, double height, int sides)
        {
            var mesh = new MeshGeometry3D();
            var apex = new Point3D(0, height / 2.0, 0);
            mesh.Positions.Add(apex);

            for (int i = 0; i <= sides; i++)
            {
                double angle = 2 * Math.PI * i / sides;
                double x = radius * Math.Cos(angle);
                double z = radius * Math.Sin(angle);
                mesh.Positions.Add(new Point3D(x, -height / 2.0, z));
            }

            for (int i = 1; i <= sides; i++)
            {
                mesh.TriangleIndices.Add(0);
                mesh.TriangleIndices.Add(i);
                mesh.TriangleIndices.Add(i + 1);
            }
            return mesh;
        }

        public static MeshGeometry3D CreateOctahedronGeometry(double radius, double height)
        {
            var mesh = new MeshGeometry3D();
            mesh.Positions.Add(new Point3D(0, height / 2.0, 0));  // Top
            mesh.Positions.Add(new Point3D(radius, 0, 0));
            mesh.Positions.Add(new Point3D(0, 0, radius));
            mesh.Positions.Add(new Point3D(-radius, 0, 0));
            mesh.Positions.Add(new Point3D(0, 0, -radius));
            mesh.Positions.Add(new Point3D(0, -height / 2.0, 0)); // Bottom

            // Top pyramid
            mesh.TriangleIndices.Add(0); mesh.TriangleIndices.Add(1); mesh.TriangleIndices.Add(2);
            mesh.TriangleIndices.Add(0); mesh.TriangleIndices.Add(2); mesh.TriangleIndices.Add(3);
            mesh.TriangleIndices.Add(0); mesh.TriangleIndices.Add(3); mesh.TriangleIndices.Add(4);
            mesh.TriangleIndices.Add(0); mesh.TriangleIndices.Add(4); mesh.TriangleIndices.Add(1);

            // Bottom pyramid
            mesh.TriangleIndices.Add(5); mesh.TriangleIndices.Add(2); mesh.TriangleIndices.Add(1);
            mesh.TriangleIndices.Add(5); mesh.TriangleIndices.Add(3); mesh.TriangleIndices.Add(2);
            mesh.TriangleIndices.Add(5); mesh.TriangleIndices.Add(4); mesh.TriangleIndices.Add(3);
            mesh.TriangleIndices.Add(5); mesh.TriangleIndices.Add(1); mesh.TriangleIndices.Add(4);
            return mesh;
        }

        public static MeshGeometry3D CreateTorusGeometry(double majorRadius, double minorRadius, int majorSlices, int minorSlices)
        {
            var mesh = new MeshGeometry3D();
            for (int i = 0; i <= majorSlices; i++)
            {
                double u = i * 2 * Math.PI / majorSlices;
                double cosU = Math.Cos(u);
                double sinU = Math.Sin(u);

                for (int j = 0; j <= minorSlices; j++)
                {
                    double v = j * 2 * Math.PI / minorSlices;
                    double cosV = Math.Cos(v);
                    double sinV = Math.Sin(v);

                    double x = (majorRadius + minorRadius * cosV) * cosU;
                    double y = minorRadius * sinV;
                    double z = (majorRadius + minorRadius * cosV) * sinU;

                    mesh.Positions.Add(new Point3D(x, y, z));
                }
            }

            for (int i = 0; i < majorSlices; i++)
            {
                for (int j = 0; j < minorSlices; j++)
                {
                    int first = (i * (minorSlices + 1)) + j;
                    int second = first + minorSlices + 1;

                    mesh.TriangleIndices.Add(first);
                    mesh.TriangleIndices.Add(second);
                    mesh.TriangleIndices.Add(first + 1);

                    mesh.TriangleIndices.Add(second);
                    mesh.TriangleIndices.Add(second + 1);
                    mesh.TriangleIndices.Add(first + 1);
                }
            }
            return mesh;
        }

        #endregion

        #region OBJ Generation

        private static void GenerateObjCube(string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("# Sample Cube OBJ");
            sb.AppendLine("v -1.0 -1.0  1.0");
            sb.AppendLine("v  1.0 -1.0  1.0");
            sb.AppendLine("v  1.0  1.0  1.0");
            sb.AppendLine("v -1.0  1.0  1.0");
            sb.AppendLine("v -1.0 -1.0 -1.0");
            sb.AppendLine("v  1.0 -1.0 -1.0");
            sb.AppendLine("v  1.0  1.0 -1.0");
            sb.AppendLine("v -1.0  1.0 -1.0");
            sb.AppendLine("f 1 2 3 4");
            sb.AppendLine("f 8 7 6 5");
            sb.AppendLine("f 4 3 7 8");
            sb.AppendLine("f 5 6 2 1");
            sb.AppendLine("f 2 6 7 3");
            sb.AppendLine("f 5 1 4 8");
            File.WriteAllText(filePath, sb.ToString());
        }

        private static void GenerateObjDiamond(string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("# Sample Diamond OBJ");
            sb.AppendLine("v 0.0 2.0 0.0");
            sb.AppendLine("v 1.5 0.0 0.0");
            sb.AppendLine("v 0.0 0.0 1.5");
            sb.AppendLine("v -1.5 0.0 0.0");
            sb.AppendLine("v 0.0 0.0 -1.5");
            sb.AppendLine("v 0.0 -2.0 0.0");
            sb.AppendLine("f 1 2 3");
            sb.AppendLine("f 1 3 4");
            sb.AppendLine("f 1 4 5");
            sb.AppendLine("f 1 5 2");
            sb.AppendLine("f 6 3 2");
            sb.AppendLine("f 6 4 3");
            sb.AppendLine("f 6 5 4");
            sb.AppendLine("f 6 2 5");
            File.WriteAllText(filePath, sb.ToString());
        }

        private static void GenerateObjPyramid(string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("# Sample Pyramid OBJ");
            sb.AppendLine("v 0.0 2.0 0.0");
            sb.AppendLine("v -1.5 0.0 -1.5");
            sb.AppendLine("v 1.5 0.0 -1.5");
            sb.AppendLine("v 1.5 0.0 1.5");
            sb.AppendLine("v -1.5 0.0 1.5");
            sb.AppendLine("f 1 2 3");
            sb.AppendLine("f 1 3 4");
            sb.AppendLine("f 1 4 5");
            sb.AppendLine("f 1 5 2");
            sb.AppendLine("f 5 4 3 2");
            File.WriteAllText(filePath, sb.ToString());
        }

        #endregion
    }
}
