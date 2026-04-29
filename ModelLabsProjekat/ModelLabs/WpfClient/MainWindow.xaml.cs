using FTN.Common;
using FTN.ServiceContracts;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfClient
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Connection connection;
        private ModelResourcesDesc modelResDesc;
        public MainWindow()
        {
            InitializeComponent();

            // Initialize connection and model descriptions
            modelResDesc = new ModelResourcesDesc();

            try
            {
                connection = new Connection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to create connection: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            // Load GIDs on startup
            LoadGids();
            loadModelCodes();
            LoadGidsForRel();
        }

        private void LoadGids()
        {
            ComboGids.Items.Clear();

            if (connection == null)
            {
                return;
            }

            try
            {
                List<long> gids = connection.GetAllGids();

                // Show as hex string (0x...)
                foreach (long gid in gids.OrderBy(g => g))
                {
                    var item = new ComboBoxItem()
                    {
                        Content = string.Format("0x{0:x16}", gid),
                        Tag = gid
                    };
                    ComboGids.Items.Add(item);
                }

                if (ComboGids.Items.Count > 0)
                {
                    ComboGids.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading GIDs: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void loadModelCodes()
        {
            ComboModelCodes.Items.Clear();
            if (connection == null)
            {
                return;
            }

            try
            {
                List<DMSType> types = connection.GetAllDMSTypes();
                foreach (DMSType type in types)
                {
                    var item = new ComboBoxItem()
                    {
                        Content = Enum.GetName(typeof(DMSType), type).ToString(),
                        Tag = type
                    };
                    ComboModelCodes.Items.Add(item);
                }

                if (ComboModelCodes.Items.Count > 0)
                {
                    ComboModelCodes.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading DMSTypes: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadGidsForRel()
        {
            ComboGidsRel.Items.Clear();

            if (connection == null)
            {
                return;
            }

            try
            {
                List<long> gids = connection.GetAllGids();

                // Show as hex string (0x...)
                foreach (long gid in gids.OrderBy(g => g))
                {
                    var item = new ComboBoxItem()
                    {
                        Content = string.Format("0x{0:x16}", gid),
                        Tag = gid
                    };
                    ComboGidsRel.Items.Add(item);
                }

                if (ComboGidsRel.Items.Count > 0)
                {
                    ComboGidsRel.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading GIDs: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRefreshGids_Click(object sender, RoutedEventArgs e)
        {
            LoadGids();
            StackAttributes.Children.Clear();
            TxtResults.Clear();
        }

        private void ComboGids_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            StackAttributes.Children.Clear();
            TxtResults.Clear();

            if (ComboGids.SelectedItem == null) return;

            if (!(ComboGids.SelectedItem is ComboBoxItem selItem)) return;
            if (!(selItem.Tag is long selectedGid)) return;

            try
            {
                // Get all property ids for this entity
                List<ModelCode> props = modelResDesc.GetAllPropertyIdsForEntityId(selectedGid);

                // Build checkboxes
                foreach (ModelCode mc in props)
                {
                    CheckBox cb = new CheckBox()
                    {
                        Content = mc.ToString(),
                        Tag = mc,
                        Margin = new Thickness(2, 2, 2, 2)
                    };

                    // Pre-check IDOBJ_GID so it's easy to include if desired (optional)
                    if (mc == ModelCode.IDOBJ_GID)
                    {
                        cb.IsChecked = true;
                    }

                    StackAttributes.Children.Add(cb);
                }

                if (props.Count == 0)
                {
                    StackAttributes.Children.Add(new TextBlock() { Text = "(no attributes found)", FontStyle = FontStyles.Italic });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error listing attributes: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnGetValues_Click(object sender, RoutedEventArgs e)
        {
            TxtResults.Clear();

            if (ComboGids.SelectedItem == null)
            {
                MessageBox.Show("Please select a GID first.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!(ComboGids.SelectedItem is ComboBoxItem selItem)) return;
            if (!(selItem.Tag is long selectedGid)) return;

            // Collect checked attributes
            List<ModelCode> selectedProps = new List<ModelCode>();
            foreach (var child in StackAttributes.Children)
            {
                if (child is CheckBox cb && cb.IsChecked == true)
                {
                    if (cb.Tag is ModelCode mc)
                    {
                        selectedProps.Add(mc);
                    }
                }
            }

            if (selectedProps.Count == 0)
            {
                var res = MessageBox.Show("No attributes selected. Do you want to fetch only GID?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (res == MessageBoxResult.No) return;
                selectedProps.Add(ModelCode.IDOBJ_GID);
            }

            try
            {
                string result = connection.GetValues(selectedGid, selectedProps);
                TxtResults.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching values: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Check reference
        private static bool IsReferenceProperty(ModelCode mc)
        {
            long attrType = ((long)mc) & (long)ModelCodeMask.MASK_ATTRIBUTE_TYPE;
            return attrType == 0x09 || attrType == 0x19; // Reference or ReferenceVector
        }

        private static bool IsReferenceVector(ModelCode mc)
        {
            long attrType = ((long)mc) & (long)ModelCodeMask.MASK_ATTRIBUTE_TYPE;
            return attrType == 0x19; // ReferenceVector
        }

        private ModelCode GetMCFromRef(ModelCode reference)
        {
            string ss = reference.ToString();

            string res;

            string refSs = ss.Split('_')[1];

            if (IsReferenceVector(reference))
            {
                res = refSs.Remove((refSs.Length)-1, 1);

                ModelCodeHelper.GetModelCodeFromString(res, out ModelCode resultMcVec);
                return resultMcVec;
            }

            ModelCodeHelper.GetModelCodeFromString(refSs, out ModelCode result);
            return result;

        }


        // Optional cleanup
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            try
            {
                if (connection != null)
                {
                    connection.Dispose();
                }
            }
            catch { }
        }

        

        private void ComboModelCodes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            StackProperties.Children.Clear();
            TxtExtentResults.Clear();

            if (ComboModelCodes.SelectedItem == null) return;

            if (!(ComboModelCodes.SelectedItem is ComboBoxItem selItem)) return;
            if (!(selItem.Tag is DMSType selectedCode)) return;

            try
            {
                // Get all property ids for this entity
                List<ModelCode> props = modelResDesc.GetAllPropertyIds(selectedCode);

                // Build checkboxes
                foreach (ModelCode mc in props)
                {
                    CheckBox cb = new CheckBox()
                    {
                        Content = mc.ToString(),
                        Tag = mc,
                        Margin = new Thickness(2, 2, 2, 2)
                    };

                    // Pre-check IDOBJ_GID so it's easy to include if desired (optional)
                    if (mc == ModelCode.IDOBJ_GID)
                    {
                        cb.IsChecked = true;
                    }

                    StackProperties.Children.Add(cb);
                }

                if (props.Count == 0)
                {
                    StackProperties.Children.Add(new TextBlock() { Text = "(no attributes found)", FontStyle = FontStyles.Italic });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error listing attributes: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRefreshCods_Click(object sender, RoutedEventArgs e)
        {
            loadModelCodes();
            StackProperties.Children.Clear();
            TxtExtentResults.Clear();
        }

        private void BtnGetExtentValues_Click(object sender, RoutedEventArgs e)
        {
            TxtExtentResults.Clear();

            if (ComboModelCodes.SelectedItem == null)
            {
                MessageBox.Show("Please select a GID first.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!(ComboModelCodes.SelectedItem is ComboBoxItem selItem)) return;
            if (!(selItem.Tag is DMSType selectedCode)) return;

            // Collect checked attributes
            List<ModelCode> selectedProps = new List<ModelCode>();
            foreach (var child in StackProperties.Children)
            {
                if (child is CheckBox cb && cb.IsChecked == true)
                {
                    if (cb.Tag is ModelCode mc)
                    {
                        selectedProps.Add(mc);
                    }
                }
            }

            if (selectedProps.Count == 0)
            {
                var res = MessageBox.Show("No attributes selected. Do you want to fetch only GID?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (res == MessageBoxResult.No) return;
                selectedProps.Add(ModelCode.IDOBJ_GID);
            }

            try
            {
                string result = connection.GetExtentValues(selectedCode, selectedProps);
                TxtExtentResults.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching values: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ComboGidsRel_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            StackPropertiesRel.Children.Clear();
            TxtRelatedResults.Clear();
            ComboProps.Items.Clear();
            ComboTypes.Items.Clear();

            if (ComboGidsRel.SelectedItem == null) return;

            if (!(ComboGidsRel.SelectedItem is ComboBoxItem selItem)) return;
            if (!(selItem.Tag is long selectedGid)) return;

            try
            {
                // Get all property ids for this entity
                ModelCode mcd = modelResDesc.GetModelCodeFromId(selectedGid);
                List<ModelCode> props = modelResDesc.GetAllPropertyIdsForEntityId(selectedGid);

                foreach (ModelCode mc in props.Where(IsReferenceProperty))
                {
                    var item = new ComboBoxItem()
                    {
                        Content = mc.ToString(),
                        Tag = mc
                    };
                    ComboProps.Items.Add(item);
                }

                if (ComboProps.Items.Count > 0)
                {
                    ComboProps.SelectedIndex = 0;
                }
                else
                {
                    ComboProps.Items.Add(new ComboBoxItem
                    {
                        Content = "(no reference properties)",
                        Tag = null
                    });
                    ComboProps.SelectedIndex = 0;
                }

                /*if (props.Count == 0)
                {
                    StackAttributes.Children.Add(new TextBlock() { Text = "(no attributes found)", FontStyle = FontStyles.Italic });
                }*/
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error listing attributes: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnGetRelatedtValues_Click(object sender, RoutedEventArgs e)
        {
            TxtRelatedResults.Clear();

            if (ComboGidsRel.SelectedItem == null)
            {
                MessageBox.Show("Please select a GID first.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!(ComboGidsRel.SelectedItem is ComboBoxItem selItem)) return;
            if (!(selItem.Tag is long selectedGid)) return;

            //Collect DMS Type
            Association association = new Association();

            if (!(ComboProps.SelectedItem is ComboBoxItem selItemProps)) return;
            if (!(selItemProps.Tag is ModelCode selectedMC)) return;

            association.PropertyId = selectedMC;

            if (!(ComboTypes.SelectedItem is ComboBoxItem selItemTypes)) return;
            if (!(selItemTypes.Tag is DMSType selectedType)) return;

            association.Type = modelResDesc.GetModelCodeFromType(selectedType);


            // Collect checked attributes
            List<ModelCode> selectedProps = new List<ModelCode>();
            foreach (var child in StackPropertiesRel.Children)
            {
                if (child is CheckBox cb && cb.IsChecked == true)
                {
                    if (cb.Tag is ModelCode mc)
                    {
                        selectedProps.Add(mc);
                    }
                }
            }

            if (selectedProps.Count == 0)
            {
                var res = MessageBox.Show("No attributes selected. Do you want to fetch only GID?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (res == MessageBoxResult.No) return;
                selectedProps.Add(ModelCode.IDOBJ_GID);
            }

            try
            {
                string result = connection.GetRelatedValues(selectedGid, association, selectedProps);
                TxtRelatedResults.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching values: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRefreshRel_Click(object sender, RoutedEventArgs e)
        {
            LoadGidsForRel();
            StackPropertiesRel.Children.Clear();
            TxtRelatedResults.Clear();
        }

        private void ComboTypes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            StackPropertiesRel.Children.Clear();
            TxtRelatedResults.Clear();

            if (ComboTypes.SelectedItem == null) return;

            if (!(ComboTypes.SelectedItem is ComboBoxItem selItem)) return;
            if (!(selItem.Tag is DMSType selectedCode)) return;

            try
            {
                // Get all property ids for this entity
                List<ModelCode> props = modelResDesc.GetAllPropertyIds(selectedCode);

                // Build checkboxes
                foreach (ModelCode mc in props)
                {
                    CheckBox cb = new CheckBox()
                    {
                        Content = mc.ToString(),
                        Tag = mc,
                        Margin = new Thickness(2, 2, 2, 2)
                    };

                    // Pre-check IDOBJ_GID so it's easy to include if desired (optional)
                    if (mc == ModelCode.IDOBJ_GID)
                    {
                        cb.IsChecked = true;
                    }

                    StackPropertiesRel.Children.Add(cb);
                }

                if (props.Count == 0)
                {
                    StackPropertiesRel.Children.Add(new TextBlock() { Text = "(no attributes found)", FontStyle = FontStyles.Italic });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error listing attributes: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ComboProps_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            StackPropertiesRel.Children.Clear();
            TxtRelatedResults.Clear();
            ComboTypes.Items.Clear();

            if (ComboProps.SelectedItem == null) return;

            if (!(ComboProps.SelectedItem is ComboBoxItem selItem)) return;
            if (!(selItem.Tag is ModelCode referenceProperty)) return;

            try
            {

                ModelCode referencedMC = GetMCFromRef(referenceProperty);

                List<DMSType> leaves =  modelResDesc.GetLeaves(referencedMC);


                foreach (DMSType type in leaves)
                {

                    var item = new ComboBoxItem()
                    {
                        Content = type.ToString(),
                        Tag = type
                    };
                    ComboTypes.Items.Add(item);
                } 


                if (ComboTypes.Items.Count > 0)
                {
                    ComboTypes.SelectedIndex = 0;
                }
                else
                {
                    ComboTypes.Items.Add(new ComboBoxItem
                    {
                        Content = "(no reference properties)",
                        Tag = null
                    });
                    ComboTypes.SelectedIndex = 0;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error listing attributes: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }


        } 

    }
}
