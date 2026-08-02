using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Tarkov.Services
{
    public class PubgWeaponMetaData
    {
        public string InGameName { get; set; } = string.Empty;
        public string RealWorldName { get; set; } = string.Empty;
        public string Caliber { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public double RealWorldLengthMm { get; set; }
        public double EffectiveRangeMeters { get; set; }
        public int FireRateRpm { get; set; }
        public Color ThemeColor { get; set; }
    }

    public static class PubgWeaponCatalog
    {
        public static readonly Dictionary<string, PubgWeaponMetaData> Weapons = new Dictionary<string, PubgWeaponMetaData>
        {
            ["M416"] = new PubgWeaponMetaData
            {
                InGameName = "M416",
                RealWorldName = "Heckler & Koch HK416D",
                Caliber = "5.56×45mm NATO",
                Category = "Assault Rifle",
                RealWorldLengthMm = 885,
                EffectiveRangeMeters = 500,
                FireRateRpm = 850,
                ThemeColor = (Color)ColorConverter.ConvertFromString("#0EA5E9")
            },
            ["AKM"] = new PubgWeaponMetaData
            {
                InGameName = "AKM",
                RealWorldName = "Kalashnikov AKM (Modernized)",
                Caliber = "7.62×39mm",
                Category = "Assault Rifle",
                RealWorldLengthMm = 880,
                EffectiveRangeMeters = 400,
                FireRateRpm = 600,
                ThemeColor = (Color)ColorConverter.ConvertFromString("#EF4444")
            },
            ["Kar98k"] = new PubgWeaponMetaData
            {
                InGameName = "Kar98k",
                RealWorldName = "Mauser Karabiner 98k",
                Caliber = "7.92×57mm Mauser",
                Category = "Sniper Rifle",
                RealWorldLengthMm = 1110,
                EffectiveRangeMeters = 800,
                FireRateRpm = 45,
                ThemeColor = (Color)ColorConverter.ConvertFromString("#F59E0B")
            },
            ["AWM"] = new PubgWeaponMetaData
            {
                InGameName = "AWM",
                RealWorldName = "Accuracy International L115A3 AWM",
                Caliber = ".300 Winchester Magnum",
                Category = "Airdrop Sniper",
                RealWorldLengthMm = 1270,
                EffectiveRangeMeters = 1000,
                FireRateRpm = 35,
                ThemeColor = (Color)ColorConverter.ConvertFromString("#10B981")
            },
            ["SCAR-L"] = new PubgWeaponMetaData
            {
                InGameName = "SCAR-L",
                RealWorldName = "FN SCAR-L (MK 16)",
                Caliber = "5.56×45mm NATO",
                Category = "Assault Rifle",
                RealWorldLengthMm = 850,
                EffectiveRangeMeters = 500,
                FireRateRpm = 625,
                ThemeColor = (Color)ColorConverter.ConvertFromString("#D97706")
            },
            ["Vector"] = new PubgWeaponMetaData
            {
                InGameName = "Vector",
                RealWorldName = "KRISS Vector Gen II",
                Caliber = ".45 ACP / 9mm",
                Category = "Submachine Gun",
                RealWorldLengthMm = 617,
                EffectiveRangeMeters = 100,
                FireRateRpm = 1200,
                ThemeColor = (Color)ColorConverter.ConvertFromString("#8B5CF6")
            },
            ["UMP45"] = new PubgWeaponMetaData
            {
                InGameName = "UMP45",
                RealWorldName = "Heckler & Koch UMP45",
                Caliber = ".45 ACP",
                Category = "Submachine Gun",
                RealWorldLengthMm = 690,
                EffectiveRangeMeters = 150,
                FireRateRpm = 600,
                ThemeColor = (Color)ColorConverter.ConvertFromString("#64748B")
            },
            ["Pan"] = new PubgWeaponMetaData
            {
                InGameName = "Pan",
                RealWorldName = "Heavy Cast Iron Skillet",
                Caliber = "Level 4 Armor (Deflects Bullets)",
                Category = "Melee Weapon",
                RealWorldLengthMm = 450,
                EffectiveRangeMeters = 2,
                FireRateRpm = 120,
                ThemeColor = (Color)ColorConverter.ConvertFromString("#475569")
            }
        };

        public static Model3DGroup GenerateWeaponMesh(string key)
        {
            switch (key)
            {
                case "M416":
                    return BuildM416Mesh();
                case "AKM":
                    return BuildAkmMesh();
                case "Kar98k":
                    return BuildKar98kMesh();
                case "AWM":
                    return BuildAwmMesh();
                case "SCAR-L":
                    return BuildScarMesh();
                case "Vector":
                    return BuildVectorMesh();
                case "UMP45":
                    return BuildUmpMesh();
                case "Pan":
                    return BuildPanMesh();
                default:
                    return BuildM416Mesh();
            }
        }

        #region Detailed 3D Mesh Builders

        private static Model3DGroup BuildM416Mesh()
        {
            // HK416 Architecture: Lower/Upper receiver, Handguard with Picatinny rails, Barrel, Flash hider, Magazine, Pistol Grip, Adjustable Crane Stock, Rear/Front Sights
            var group = new Model3DGroup();

            // Colors
            var bodyMat = CreateMaterial((Color)ColorConverter.ConvertFromString("#1E293B"));
            var railMat = CreateMaterial((Color)ColorConverter.ConvertFromString("#0F172A"));
            var magMat = CreateMaterial((Color)ColorConverter.ConvertFromString("#334155"));

            // Receiver
            var receiver = SampleModelGenerator.CreateCylinderGeometry(0.35, 2.2, 16);
            group.Children.Add(new GeometryModel3D(receiver, bodyMat) { BackMaterial = bodyMat });

            // Barrel
            var barrel = SampleModelGenerator.CreateCylinderGeometry(0.12, 3.5, 16);
            var barrelModel = new GeometryModel3D(barrel, railMat) { BackMaterial = railMat };
            var transform = new Transform3DGroup();
            transform.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), 90)));
            transform.Children.Add(new TranslateTransform3D(2.0, 0, 0));
            barrelModel.Transform = transform;
            group.Children.Add(barrelModel);

            // Handguard
            var handguard = SampleModelGenerator.CreateCylinderGeometry(0.4, 2.0, 8);
            var hgModel = new GeometryModel3D(handguard, railMat) { BackMaterial = railMat };
            var hgTransform = new Transform3DGroup();
            hgTransform.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), 90)));
            hgTransform.Children.Add(new TranslateTransform3D(1.2, 0, 0));
            hgModel.Transform = hgTransform;
            group.Children.Add(hgModel);

            // Curved Magazine
            var mag = SampleModelGenerator.CreateCylinderGeometry(0.25, 1.2, 12);
            var magModel = new GeometryModel3D(mag, magMat) { BackMaterial = magMat };
            var magTrans = new Transform3DGroup();
            magTrans.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), 15)));
            magTrans.Children.Add(new TranslateTransform3D(0.2, -0.9, 0));
            magModel.Transform = magTrans;
            group.Children.Add(magModel);

            // Stock
            var stock = SampleModelGenerator.CreateConeGeometry(0.45, 1.8, 12);
            var stockModel = new GeometryModel3D(stock, bodyMat) { BackMaterial = bodyMat };
            var stockTrans = new Transform3DGroup();
            stockTrans.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), -90)));
            stockTrans.Children.Add(new TranslateTransform3D(-1.8, 0, 0));
            stockModel.Transform = stockTrans;
            group.Children.Add(stockModel);

            // Optics Sight
            var scope = SampleModelGenerator.CreateCylinderGeometry(0.22, 1.0, 16);
            var scopeModel = new GeometryModel3D(scope, CreateMaterial(Colors.DarkRed)) { BackMaterial = bodyMat };
            var scopeTrans = new Transform3DGroup();
            scopeTrans.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), 90)));
            scopeTrans.Children.Add(new TranslateTransform3D(0.0, 0.6, 0));
            scopeModel.Transform = scopeTrans;
            group.Children.Add(scopeModel);

            return group;
        }

        private static Model3DGroup BuildAkmMesh()
        {
            // AKM Architecture: Stamped receiver, Wooden Handguard & Stock, Banana Magazine, Slanted Muzzle Brake
            var group = new Model3DGroup();

            var steelMat = CreateMaterial((Color)ColorConverter.ConvertFromString("#334155"));
            var woodMat = CreateMaterial((Color)ColorConverter.ConvertFromString("#78350F"));
            var magMat = CreateMaterial((Color)ColorConverter.ConvertFromString("#9A3412")); // Orange Bakelite Mag

            // Steel Receiver
            var receiver = SampleModelGenerator.CreateCylinderGeometry(0.38, 2.0, 6);
            group.Children.Add(new GeometryModel3D(receiver, steelMat) { BackMaterial = steelMat });

            // Long Barrel
            var barrel = SampleModelGenerator.CreateCylinderGeometry(0.12, 3.8, 16);
            var bModel = new GeometryModel3D(barrel, steelMat) { BackMaterial = steelMat };
            var bTrans = new Transform3DGroup();
            bTrans.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), 90)));
            bTrans.Children.Add(new TranslateTransform3D(2.2, 0.1, 0));
            bModel.Transform = bTrans;
            group.Children.Add(bModel);

            // Wooden Handguard
            var hg = SampleModelGenerator.CreateCylinderGeometry(0.35, 1.6, 12);
            var hgModel = new GeometryModel3D(hg, woodMat) { BackMaterial = woodMat };
            var hgTrans = new Transform3DGroup();
            hgTrans.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), 90)));
            hgTrans.Children.Add(new TranslateTransform3D(1.3, -0.05, 0));
            hgModel.Transform = hgTrans;
            group.Children.Add(hgModel);

            // Iconic Wooden Stock
            var stock = SampleModelGenerator.CreateConeGeometry(0.42, 2.0, 10);
            var stockModel = new GeometryModel3D(stock, woodMat) { BackMaterial = woodMat };
            var stockTrans = new Transform3DGroup();
            stockTrans.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), -85)));
            stockTrans.Children.Add(new TranslateTransform3D(-1.9, -0.15, 0));
            stockModel.Transform = stockTrans;
            group.Children.Add(stockModel);

            // Curved 7.62 Bakelite Magazine
            var mag = SampleModelGenerator.CreateCylinderGeometry(0.28, 1.5, 12);
            var magModel = new GeometryModel3D(mag, magMat) { BackMaterial = magMat };
            var magTrans = new Transform3DGroup();
            magTrans.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), 28)));
            magTrans.Children.Add(new TranslateTransform3D(0.4, -1.0, 0));
            magModel.Transform = magTrans;
            group.Children.Add(magModel);

            return group;
        }

        private static Model3DGroup BuildKar98kMesh()
        {
            // Kar98k: Long full-length Walnut Wood stock, Steel Receiver, Bolt Action Handle, Internal Magazine
            var group = new Model3DGroup();

            var woodMat = CreateMaterial((Color)ColorConverter.ConvertFromString("#451A03"));
            var steelMat = CreateMaterial((Color)ColorConverter.ConvertFromString("#1E293B"));

            // Full Wooden Body/Stock
            var body = SampleModelGenerator.CreateCylinderGeometry(0.35, 5.0, 12);
            var bodyModel = new GeometryModel3D(body, woodMat) { BackMaterial = woodMat };
            var bodyTrans = new Transform3DGroup();
            bodyTrans.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), 90)));
            bodyTrans.Children.Add(new TranslateTransform3D(0, -0.1, 0));
            bodyModel.Transform = bodyTrans;
            group.Children.Add(bodyModel);

            // Exposed Barrel End
            var barrel = SampleModelGenerator.CreateCylinderGeometry(0.1, 2.2, 16);
            var bModel = new GeometryModel3D(barrel, steelMat) { BackMaterial = steelMat };
            var bTrans = new Transform3DGroup();
            bTrans.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), 90)));
            bTrans.Children.Add(new TranslateTransform3D(3.0, 0.05, 0));
            bModel.Transform = bTrans;
            group.Children.Add(bModel);

            // Receiver & Bolt Handle
            var bolt = SampleModelGenerator.CreateSphereGeometry(0.22, 12, 12);
            var boltModel = new GeometryModel3D(bolt, steelMat) { BackMaterial = steelMat };
            var boltTrans = new Transform3DGroup();
            boltTrans.Children.Add(new TranslateTransform3D(-0.2, 0.25, 0.25));
            boltModel.Transform = boltTrans;
            group.Children.Add(boltModel);

            return group;
        }

        private static Model3DGroup BuildAwmMesh()
        {
            // AWM: Green Synthetic Chassis, Heavy Free-Floating Barrel, Huge Muzzle Brake, Large Detachable Magazine, High-Power Sniper Scope
            var group = new Model3DGroup();

            var greenMat = CreateMaterial((Color)ColorConverter.ConvertFromString("#064E3B")); // Olive Green
            var steelMat = CreateMaterial((Color)ColorConverter.ConvertFromString("#0F172A"));
            var glassMat = CreateMaterial((Color)ColorConverter.ConvertFromString("#38BDF8"));

            // Green Synthetic Chassis
            var chassis = SampleModelGenerator.CreateCylinderGeometry(0.4, 4.8, 8);
            var chassisModel = new GeometryModel3D(chassis, greenMat) { BackMaterial = greenMat };
            var chassisTrans = new Transform3DGroup();
            chassisTrans.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), 90)));
            chassisTrans.Children.Add(new TranslateTransform3D(-0.2, -0.1, 0));
            chassisModel.Transform = chassisTrans;
            group.Children.Add(chassisModel);

            // Heavy .300 Win Mag Barrel
            var barrel = SampleModelGenerator.CreateCylinderGeometry(0.14, 4.2, 16);
            var bModel = new GeometryModel3D(barrel, steelMat) { BackMaterial = steelMat };
            var bTrans = new Transform3DGroup();
            bTrans.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), 90)));
            bTrans.Children.Add(new TranslateTransform3D(3.2, 0.1, 0));
            bModel.Transform = bTrans;
            group.Children.Add(bModel);

            // Massive Sniper Scope
            var scope = SampleModelGenerator.CreateCylinderGeometry(0.3, 1.8, 16);
            var scopeModel = new GeometryModel3D(scope, glassMat) { BackMaterial = steelMat };
            var scopeTrans = new Transform3DGroup();
            scopeTrans.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), 90)));
            scopeTrans.Children.Add(new TranslateTransform3D(0.2, 0.65, 0));
            scopeModel.Transform = scopeTrans;
            group.Children.Add(scopeModel);

            // Box Magazine
            var mag = SampleModelGenerator.CreateCylinderGeometry(0.3, 1.0, 6);
            var magModel = new GeometryModel3D(mag, steelMat) { BackMaterial = steelMat };
            var magTrans = new Transform3DGroup();
            magTrans.Children.Add(new TranslateTransform3D(0.3, -0.8, 0));
            magModel.Transform = magTrans;
            group.Children.Add(magModel);

            return group;
        }

        private static Model3DGroup BuildScarMesh()
        {
            // SCAR-L: Monolithic Upper Receiver, Desert Tan/FDE color, Folding Stock
            var group = new Model3DGroup();

            var fdeMat = CreateMaterial((Color)ColorConverter.ConvertFromString("#D97706")); // FDE Tan
            var steelMat = CreateMaterial((Color)ColorConverter.ConvertFromString("#27272A"));

            // Receiver Upper/Lower
            var receiver = SampleModelGenerator.CreateCylinderGeometry(0.42, 2.4, 8);
            var recModel = new GeometryModel3D(receiver, fdeMat) { BackMaterial = fdeMat };
            group.Children.Add(recModel);

            // Barrel
            var barrel = SampleModelGenerator.CreateCylinderGeometry(0.12, 3.0, 16);
            var bModel = new GeometryModel3D(barrel, steelMat) { BackMaterial = steelMat };
            var bTrans = new Transform3DGroup();
            bTrans.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), 90)));
            bTrans.Children.Add(new TranslateTransform3D(1.8, 0.05, 0));
            bModel.Transform = bTrans;
            group.Children.Add(bModel);

            // Boot Stock
            var stock = SampleModelGenerator.CreateCylinderGeometry(0.45, 1.8, 6);
            var stockModel = new GeometryModel3D(stock, fdeMat) { BackMaterial = fdeMat };
            var stockTrans = new Transform3DGroup();
            stockTrans.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), -90)));
            stockTrans.Children.Add(new TranslateTransform3D(-1.8, -0.1, 0));
            stockModel.Transform = stockTrans;
            group.Children.Add(stockModel);

            return group;
        }

        private static Model3DGroup BuildVectorMesh()
        {
            // KRISS Vector: Super V Recoil System, Front Magwell, Compact Submachine Gun
            var group = new Model3DGroup();

            var polymerMat = CreateMaterial((Color)ColorConverter.ConvertFromString("#1E293B"));
            var magMat = CreateMaterial((Color)ColorConverter.ConvertFromString("#475569"));

            // Super V Body
            var body = SampleModelGenerator.CreateCylinderGeometry(0.5, 1.8, 6);
            var bodyModel = new GeometryModel3D(body, polymerMat) { BackMaterial = polymerMat };
            group.Children.Add(bodyModel);

            // Short Barrel
            var barrel = SampleModelGenerator.CreateCylinderGeometry(0.1, 1.5, 16);
            var bModel = new GeometryModel3D(barrel, polymerMat) { BackMaterial = polymerMat };
            var bTrans = new Transform3DGroup();
            bTrans.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), 90)));
            bTrans.Children.Add(new TranslateTransform3D(1.2, 0.1, 0));
            bModel.Transform = bTrans;
            group.Children.Add(bModel);

            // Extended Glock Magazine
            var mag = SampleModelGenerator.CreateCylinderGeometry(0.2, 1.4, 12);
            var magModel = new GeometryModel3D(mag, magMat) { BackMaterial = magMat };
            var magTrans = new Transform3DGroup();
            magTrans.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), -10)));
            magTrans.Children.Add(new TranslateTransform3D(0.5, -0.9, 0));
            magModel.Transform = magTrans;
            group.Children.Add(magModel);

            return group;
        }

        private static Model3DGroup BuildUmpMesh()
        {
            // UMP45: Lightweight Polymer Body, Vertical Magazine
            var group = new Model3DGroup();
            var mat = CreateMaterial((Color)ColorConverter.ConvertFromString("#334155"));

            var body = SampleModelGenerator.CreateCylinderGeometry(0.38, 2.0, 8);
            group.Children.Add(new GeometryModel3D(body, mat) { BackMaterial = mat });

            var mag = SampleModelGenerator.CreateCylinderGeometry(0.18, 1.4, 6);
            var magModel = new GeometryModel3D(mag, mat) { BackMaterial = mat };
            var magTrans = new Transform3DGroup();
            magTrans.Children.Add(new TranslateTransform3D(0.3, -1.0, 0));
            magModel.Transform = magTrans;
            group.Children.Add(magModel);

            return group;
        }

        private static Model3DGroup BuildPanMesh()
        {
            // PUBG Cast Iron Skillet: Circular Pan Body + Handle (Deflects Bullets!)
            var group = new Model3DGroup();
            var ironMat = CreateMaterial((Color)ColorConverter.ConvertFromString("#0F172A")); // Deep Cast Iron Black

            // Circular Pan Base
            var panBase = SampleModelGenerator.CreateCylinderGeometry(1.6, 0.3, 32);
            var panModel = new GeometryModel3D(panBase, ironMat) { BackMaterial = ironMat };
            group.Children.Add(panModel);

            // Pan Handle
            var handle = SampleModelGenerator.CreateCylinderGeometry(0.22, 1.8, 16);
            var handleModel = new GeometryModel3D(handle, ironMat) { BackMaterial = ironMat };
            var handleTrans = new Transform3DGroup();
            handleTrans.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), 90)));
            handleTrans.Children.Add(new TranslateTransform3D(1.8, 0, 0));
            handleModel.Transform = handleTrans;
            group.Children.Add(handleModel);

            return group;
        }

        private static MaterialGroup CreateMaterial(Color color)
        {
            var mg = new MaterialGroup();
            mg.Children.Add(new DiffuseMaterial(new SolidColorBrush(color)));
            mg.Children.Add(new SpecularMaterial(new SolidColorBrush(Colors.White), 70));
            return mg;
        }

        #endregion
    }
}
