using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using HelixToolkit.Wpf;
using Microsoft.Win32;
using Tarkov.Services;

namespace Tarkov
{
    public partial class MainWindow : Window
    {
        private readonly ModelLoaderService _loaderService;
        private Model3DGroup? _currentRawModel;
        private Model3DGroup? _transformedModelGroup;
        private Color _currentMaterialColor = (Color)ColorConverter.ConvertFromString("#0EA5E9");
        private bool _isAutoRotating = false;
        private double _autoRotateAngle = 0;

        public MainWindow()
        {
            InitializeComponent();
            _loaderService = new ModelLoaderService();

            Loaded += MainWindow_Loaded;
            CompositionTarget.Rendering += CompositionTarget_Rendering;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            SampleModelGenerator.EnsureSampleFilesExist();
            LoadPresetSample("Sphere");
        }

        private void ComboPubgWeapons_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (comboPubgWeapons?.SelectedItem is ComboBoxItem item && item.Tag is string key)
            {
                LoadPubgWeapon(key);
            }
        }

        private void LoadPubgWeapon(string key)
        {
            if (!PubgWeaponCatalog.Weapons.TryGetValue(key, out var meta))
                return;

            var modelGroup = PubgWeaponCatalog.GenerateWeaponMesh(key);
            if (modelGroup != null)
            {
                _currentRawModel = modelGroup;
                _currentMaterialColor = meta.ThemeColor;
                _loaderService.ApplyMaterial(_currentRawModel, _currentMaterialColor, Colors.White, sliderOpacity.Value);
                
                DisplayModel(_currentRawModel);

                var tempFile = new FileInfo(AppDomain.CurrentDomain.BaseDirectory);
                var info = _loaderService.ExtractModelInfo(meta.RealWorldName, tempFile, _currentRawModel);
                info.FileName = $"[PUBG] {meta.InGameName} ({meta.RealWorldName})";
                info.FileFormat = "REAL-WORLD 3D MESH";

                UpdateModelStats(info);

                if (txtGunRealName != null) txtGunRealName.Text = meta.RealWorldName;
                if (txtGunCaliber != null) txtGunCaliber.Text = $"Caliber: {meta.Caliber}";
                if (txtGunCategory != null) txtGunCategory.Text = $"Category: {meta.Category}";
                if (txtGunLength != null) txtGunLength.Text = $"Real-World Length: {meta.RealWorldLengthMm} mm | Range: {meta.EffectiveRangeMeters}m";

                txtStatus.Text = $"Loaded PUBG Gun: {meta.InGameName} - {meta.RealWorldName} ({meta.Caliber})";
            }
        }

        #region Model Loading Logic

        private void LoadModelFromFile(string filePath)
        {
            try
            {
                txtStatus.Text = $"Loading model: {Path.GetFileName(filePath)}...";
                
                var (modelGroup, info) = _loaderService.LoadModel(filePath);
                if (modelGroup == null) return;

                _currentRawModel = modelGroup;

                _loaderService.ApplyMaterial(_currentRawModel, _currentMaterialColor, Colors.White, sliderOpacity.Value);
                DisplayModel(_currentRawModel);
                UpdateModelStats(info);

                txtStatus.Text = $"Successfully loaded {info.FileName} ({info.VertexCount:N0} vertices, {info.TriangleCount:N0} triangles).";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load 3D model:\n{ex.Message}", "Error Loading 3D Model", MessageBoxButton.OK, MessageBoxImage.Error);
                txtStatus.Text = "Error loading model file.";
            }
        }

        private void DisplayModel(Model3DGroup modelGroup)
        {
            modelVisualContainer.Content = null;

            _transformedModelGroup = modelGroup;
            modelVisualContainer.Content = _transformedModelGroup;

            ApplyTransformations();

            helixViewport.ResetCamera();
            helixViewport.ZoomExtents();
        }

        private void UpdateModelStats(ModelInfo info)
        {
            txtFileName.Text = info.FileName;
            txtFileFormat.Text = info.FileFormat;
            txtFileSize.Text = FormatBytes(info.FileSizeBytes);
            txtVertexCount.Text = info.VertexCount.ToString("N0");
            txtTriangleCount.Text = info.TriangleCount.ToString("N0");
            
            var box = info.BoundingBox;
            txtBoundingBox.Text = $"{box.SizeX:F2} × {box.SizeY:F2} × {box.SizeZ:F2}";
        }

        #endregion

        #region Sample Models & Toolbar Actions

        private void BtnOpenModel_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Title = "Open 3D Model File",
                Filter = "All Supported 3D Models|*.obj;*.stl;*.3ds;*.off;*.ply|Wavefront OBJ (*.obj)|*.obj|Stereolithography STL (*.stl)|*.stl|3D Studio (*.3ds)|*.3ds|OFF Models (*.off)|*.off|All Files (*.*)|*.*"
            };

            if (dlg.ShowDialog() == true)
            {
                LoadModelFromFile(dlg.FileName);
            }
        }

        private void LoadPresetSample(string presetName)
        {
            Model3DGroup? modelGroup = null;

            switch (presetName)
            {
                case "Teapot":
                    modelGroup = SampleModelGenerator.CreateTeapotMesh();
                    break;
                case "Gear":
                    modelGroup = SampleModelGenerator.CreateGearMesh();
                    break;
                case "Rocket":
                    modelGroup = SampleModelGenerator.CreateRocketMesh();
                    break;
                case "Diamond":
                    modelGroup = SampleModelGenerator.CreateDiamondMesh();
                    break;
                case "Torus":
                    modelGroup = SampleModelGenerator.CreateTorusMesh();
                    break;
                case "Sphere":
                    modelGroup = SampleModelGenerator.CreateSphereMesh();
                    break;
            }

            if (modelGroup != null)
            {
                _currentRawModel = modelGroup;
                _loaderService.ApplyMaterial(_currentRawModel, _currentMaterialColor, Colors.White, sliderOpacity.Value);
                
                DisplayModel(_currentRawModel);

                var tempFile = new FileInfo(AppDomain.CurrentDomain.BaseDirectory);
                var info = _loaderService.ExtractModelInfo(presetName, tempFile, _currentRawModel);
                info.FileName = $"[Sample] {presetName}";
                info.FileFormat = "PROCEDURAL MESH";

                UpdateModelStats(info);

                if (txtGunRealName != null) txtGunRealName.Text = $"Sample {presetName}";
                if (txtGunCaliber != null) txtGunCaliber.Text = "Type: 3D Procedural Mesh";
                if (txtGunCategory != null) txtGunCategory.Text = "Category: Geometric Primitive";
                if (txtGunLength != null) txtGunLength.Text = "Origin: Procedural Mesh Generator";

                txtStatus.Text = $"Loaded preset sample model: {presetName}.";
            }
        }

        private void BtnSampleTeapot_Click(object sender, RoutedEventArgs e) => LoadPresetSample("Teapot");
        private void BtnSampleGear_Click(object sender, RoutedEventArgs e) => LoadPresetSample("Gear");
        private void BtnSampleRocket_Click(object sender, RoutedEventArgs e) => LoadPresetSample("Rocket");
        private void BtnSampleDiamond_Click(object sender, RoutedEventArgs e) => LoadPresetSample("Diamond");
        private void BtnSampleTorus_Click(object sender, RoutedEventArgs e) => LoadPresetSample("Torus");
        private void BtnSampleSphere_Click(object sender, RoutedEventArgs e) => LoadPresetSample("Sphere");

        private void BtnClearViewport_Click(object sender, RoutedEventArgs e)
        {
            modelVisualContainer.Content = null;
            _currentRawModel = null;
            _transformedModelGroup = null;

            txtFileName.Text = "No Model Loaded";
            txtFileFormat.Text = "N/A";
            txtFileSize.Text = "N/A";
            txtVertexCount.Text = "0";
            txtTriangleCount.Text = "0";
            txtBoundingBox.Text = "0 × 0 × 0";

            txtStatus.Text = "Viewport cleared.";
        }

        private void BtnScreenshot_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var saveDlg = new SaveFileDialog
                {
                    Title = "Save Viewport Render PNG",
                    Filter = "PNG Image (*.png)|*.png",
                    FileName = $"Tarkov3D_Render_{DateTime.Now:yyyyMMdd_HHmmss}.png"
                };

                if (saveDlg.ShowDialog() == true)
                {
                    int width = (int)Math.Max(helixViewport.ActualWidth, 800);
                    int height = (int)Math.Max(helixViewport.ActualHeight, 600);

                    var renderBitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
                    renderBitmap.Render(helixViewport);

                    var encoder = new PngBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(renderBitmap));

                    using (var fs = File.Create(saveDlg.FileName))
                    {
                        encoder.Save(fs);
                    }

                    MessageBox.Show($"Render saved successfully to:\n{saveDlg.FileName}", "Screenshot Saved", MessageBoxButton.OK, MessageBoxImage.Information);
                    txtStatus.Text = $"Saved screenshot to {Path.GetFileName(saveDlg.FileName)}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to capture screenshot:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region Transformations & Material Styling

        private void ApplyTransformations()
        {
            if (_transformedModelGroup == null) return;

            double scale = sliderScale.Value;
            double rotX = sliderRotX.Value;
            double rotY = sliderRotY.Value;
            double rotZ = sliderRotZ.Value;

            txtScaleValue.Text = $"{scale:F1}x";
            txtRotXValue.Text = $"{rotX:F0}°";
            txtRotYValue.Text = $"{rotY:F0}°";
            txtRotZValue.Text = $"{rotZ:F0}°";

            var transformGroup = new Transform3DGroup();

            transformGroup.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(1, 0, 0), rotX)));
            transformGroup.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 1, 0), rotY)));
            transformGroup.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), rotZ + _autoRotateAngle)));
            transformGroup.Children.Add(new ScaleTransform3D(scale, scale, scale));

            _transformedModelGroup.Transform = transformGroup;
        }

        private void Transform_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            ApplyTransformations();
        }

        private void BtnResetTransforms_Click(object sender, RoutedEventArgs e)
        {
            sliderScale.Value = 1.0;
            sliderRotX.Value = 0;
            sliderRotY.Value = 0;
            sliderRotZ.Value = 0;
            _autoRotateAngle = 0;
            ApplyTransformations();
        }

        private void BtnCenterModel_Click(object sender, RoutedEventArgs e)
        {
            if (_currentRawModel != null)
            {
                _loaderService.CenterAndScaleToOrigin(_currentRawModel, 4.0);
                helixViewport.ResetCamera();
                helixViewport.ZoomExtents();
            }
        }

        private void ColorPreset_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string hexColor)
            {
                try
                {
                    _currentMaterialColor = (Color)ColorConverter.ConvertFromString(hexColor);
                    UpdateCurrentMaterial();
                }
                catch { }
            }
        }

        private void SliderOpacity_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (txtOpacityVal != null)
            {
                txtOpacityVal.Text = $"{sliderOpacity.Value * 100:F0}%";
            }
            UpdateCurrentMaterial();
        }

        private void UpdateCurrentMaterial()
        {
            if (_currentRawModel != null)
            {
                _loaderService.ApplyMaterial(_currentRawModel, _currentMaterialColor, Colors.White, sliderOpacity.Value);
            }
        }

        private void ComboRenderMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (comboRenderMode == null || _currentRawModel == null) return;

            string selected = (comboRenderMode.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
            bool wireframe = selected.Contains("Wireframe");

            if (wireframe)
            {
                _loaderService.ApplyMaterial(_currentRawModel, _currentMaterialColor, Colors.DarkGray, 0.4);
            }
            else
            {
                UpdateCurrentMaterial();
            }
        }

        #endregion

        #region Camera View Controls & Auto-Rotation

        private void SetCameraView(Vector3D lookDirection, Vector3D upDirection)
        {
            if (helixViewport.Camera is ProjectionCamera camera)
            {
                double distance = 12;
                Point3D target = new Point3D(0, 0, 0);
                camera.Position = target - (lookDirection * distance);
                camera.LookDirection = lookDirection * distance;
                camera.UpDirection = upDirection;
                helixViewport.ZoomExtents();
            }
        }

        private void BtnResetCamera_Click(object sender, RoutedEventArgs e)
        {
            helixViewport.ResetCamera();
            helixViewport.ZoomExtents();
        }

        private void BtnViewTop_Click(object sender, RoutedEventArgs e) => SetCameraView(new Vector3D(0, 0, -1), new Vector3D(0, 1, 0));
        private void BtnViewFront_Click(object sender, RoutedEventArgs e) => SetCameraView(new Vector3D(0, 1, 0), new Vector3D(0, 0, 1));
        private void BtnViewSide_Click(object sender, RoutedEventArgs e) => SetCameraView(new Vector3D(-1, 0, 0), new Vector3D(0, 0, 1));
        private void BtnViewIso_Click(object sender, RoutedEventArgs e) => SetCameraView(new Vector3D(-1, 1, -1), new Vector3D(0, 0, 1));

        private void BtnAutoRotate_Click(object sender, RoutedEventArgs e)
        {
            _isAutoRotating = !_isAutoRotating;
            btnAutoRotate.Content = _isAutoRotating ? "⏸️ Pause Rotation" : "🔄 Auto Rotate";
        }

        private void CompositionTarget_Rendering(object? sender, EventArgs e)
        {
            if (_isAutoRotating && _transformedModelGroup != null)
            {
                _autoRotateAngle = (_autoRotateAngle + 0.8) % 360;
                ApplyTransformations();
            }
        }

        #endregion

        #region Viewport Settings & Drag and Drop

        private void ChkShowGrid_Changed(object sender, RoutedEventArgs e)
        {
            if (gridLines != null && helixViewport != null)
            {
                if (chkShowGrid.IsChecked == true)
                {
                    if (!helixViewport.Children.Contains(gridLines))
                        helixViewport.Children.Add(gridLines);
                }
                else
                {
                    helixViewport.Children.Remove(gridLines);
                }
            }
        }

        private void ChkShowAxes_Changed(object sender, RoutedEventArgs e)
        {
            if (helixViewport != null)
            {
                helixViewport.ShowCoordinateSystem = chkShowAxes.IsChecked == true;
            }
        }

        private void ChkShowViewCube_Changed(object sender, RoutedEventArgs e)
        {
            if (helixViewport != null)
            {
                helixViewport.ShowViewCube = chkShowViewCube.IsChecked == true;
            }
        }

        private void ComboBgTheme_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (comboBgTheme == null || helixViewport == null) return;

            string choice = (comboBgTheme.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
            switch (choice)
            {
                case "Deep Charcoal":
                    helixViewport.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#18181B"));
                    break;
                case "Pitch Black":
                    helixViewport.Background = new SolidColorBrush(Colors.Black);
                    break;
                case "Studio Gradient":
                    var grad = new LinearGradientBrush(
                        (Color)ColorConverter.ConvertFromString("#3B82F6"),
                        (Color)ColorConverter.ConvertFromString("#1E1B4B"),
                        new Point(0.5, 0), new Point(0.5, 1));
                    helixViewport.Background = grad;
                    break;
                default:
                    helixViewport.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0F172A"));
                    break;
            }
        }

        private void ComboMouseMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (comboMouseMode == null || helixViewport == null) return;

            int index = comboMouseMode.SelectedIndex;
            switch (index)
            {
                case 0: // Right-Click Rotate / Left-Click Pan
                    helixViewport.RotateGesture = new MouseGesture(MouseAction.RightClick);
                    helixViewport.RotateGesture2 = new MouseGesture(MouseAction.None);
                    helixViewport.PanGesture = new MouseGesture(MouseAction.LeftClick);
                    helixViewport.PanGesture2 = new MouseGesture(MouseAction.MiddleClick);
                    if (txtControlHints != null)
                        txtControlHints.Text = "Controls: Right-Click Drag = Rotate  |  Left-Click Drag = Pan  |  Wheel = Zoom";
                    break;
                case 1: // Left-Click Rotate / Right-Click Pan
                    helixViewport.RotateGesture = new MouseGesture(MouseAction.LeftClick);
                    helixViewport.RotateGesture2 = new MouseGesture(MouseAction.None);
                    helixViewport.PanGesture = new MouseGesture(MouseAction.RightClick);
                    helixViewport.PanGesture2 = new MouseGesture(MouseAction.MiddleClick);
                    if (txtControlHints != null)
                        txtControlHints.Text = "Controls: Left-Click Drag = Rotate  |  Right-Click Drag = Pan  |  Wheel = Zoom";
                    break;
                case 2: // Both Left & Right Click Rotate
                    helixViewport.RotateGesture = new MouseGesture(MouseAction.RightClick);
                    helixViewport.RotateGesture2 = new MouseGesture(MouseAction.LeftClick);
                    helixViewport.PanGesture = new MouseGesture(MouseAction.MiddleClick);
                    helixViewport.PanGesture2 = new MouseGesture(MouseAction.LeftClick, ModifierKeys.Shift);
                    if (txtControlHints != null)
                        txtControlHints.Text = "Controls: Right or Left Click Drag = Rotate  |  Middle / Shift+Click Drag = Pan  |  Wheel = Zoom";
                    break;
            }
        }

        private void Window_DragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effects = DragDropEffects.Copy;
                dragOverlay.Visibility = Visibility.Visible;
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }
            e.Handled = true;
        }

        private void Window_Drop(object sender, DragEventArgs e)
        {
            dragOverlay.Visibility = Visibility.Collapsed;
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files.Length > 0)
                {
                    LoadModelFromFile(files[0]);
                }
            }
        }

        #endregion

        #region Helper Utilities

        private static string FormatBytes(long bytes)
        {
            if (bytes <= 0) return "0 B";
            string[] suffixes = { "B", "KB", "MB", "GB" };
            int order = 0;
            double size = bytes;
            while (size >= 1024 && order < suffixes.Length - 1)
            {
                order++;
                size /= 1024;
            }
            return $"{size:F1} {suffixes[order]}";
        }

        #endregion
    }
}