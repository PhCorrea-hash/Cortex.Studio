using Cortex.Studio.Documents.Models;
using Cortex.Studio.Global.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cortex.Studio.Forms.Documents
{
    public partial class CxDocumentRuleConfigModal : Form
    {
        private readonly CxDocumentRule _workingRule;

        private TextBox _txtName = default!;
        private TextBox _txtDescription = default!;
        private ComboBox _cbRuleType = default!;
        private NumericUpDown _numOrder = default!;
        private CheckBox _chkEnabled = default!;

        private ListBox _lstParameters = default!;
        private TextBox _txtParameterKey = default!;
        private TextBox _txtParameterValue = default!;

        private readonly Dictionary<string, string> _parameters = new();

        public CxDocumentRule Rule { get; private set; }

        public CxDocumentRuleConfigModal(CxDocumentRule? rule = null)
        {
            _workingRule = rule?.Clone() ?? CreateEmptyRule();
            Rule = _workingRule;

            InitializeModal();
            BuildLayout();
            LoadRuleIntoFields();
        }

        private void LoadRuleIntoFields()
        {
            _txtName.Text = _workingRule.Name;
            _txtDescription.Text = _workingRule.Description;
            _cbRuleType.SelectedItem = _workingRule.RuleType.ToString();
            _numOrder.Value = _workingRule.Order;
            _chkEnabled.Checked = _workingRule.Enabled;

            _parameters.Clear();

            foreach (KeyValuePair<string, string> parameter in _workingRule.Parameters)
                _parameters[parameter.Key] = parameter.Value;

            RefreshParameters();
        }

        private void SaveRule()
        {
            if (string.IsNullOrWhiteSpace(_txtName.Text))
            {
                MessageBox.Show(
                    "Informe o nome da regra.",
                    "Regra",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                _txtName.Focus();
                return;
            }

            if (!Enum.TryParse(_cbRuleType.Text, out ECxDocumentRuleType ruleType))
            {
                MessageBox.Show(
                    "Selecione um tipo de regra válido.",
                    "Regra",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            _workingRule.Name = _txtName.Text.Trim();
            _workingRule.Description = _txtDescription.Text.Trim();
            _workingRule.RuleType = ruleType;
            _workingRule.Order = Convert.ToInt32(_numOrder.Value);
            _workingRule.Enabled = _chkEnabled.Checked;
            _workingRule.Parameters = _parameters.ToDictionary(x => x.Key, x => x.Value);

            Rule = _workingRule;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void AddParameter()
        {
            string key = _txtParameterKey.Text.Trim();
            string value = _txtParameterValue.Text.Trim();

            if (string.IsNullOrWhiteSpace(key))
                return;

            if (_parameters.ContainsKey(key))
                return;

            _parameters[key] = value;

            RefreshParameters();
            ClearParameterFields();
        }

        private void EditParameter()
        {
            if (_lstParameters.SelectedIndex < 0)
                return;

            string? selected = _lstParameters.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(selected))
                return;

            string oldKey = selected.Split('=')[0].Trim();

            string newKey = _txtParameterKey.Text.Trim();
            string newValue = _txtParameterValue.Text.Trim();

            if (string.IsNullOrWhiteSpace(newKey))
                return;

            if (!oldKey.Equals(newKey, StringComparison.OrdinalIgnoreCase))
                _parameters.Remove(oldKey);

            _parameters[newKey] = newValue;

            RefreshParameters();
            ClearParameterFields();
        }

        private void RemoveParameter()
        {
            if (_lstParameters.SelectedIndex < 0)
                return;

            string? selected = _lstParameters.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(selected))
                return;

            string key = selected.Split('=')[0].Trim();

            _parameters.Remove(key);

            RefreshParameters();
            ClearParameterFields();
        }

        private void FillParameterFields()
        {
            if (_lstParameters.SelectedIndex < 0)
                return;

            string? selected = _lstParameters.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(selected))
                return;

            string key = selected.Split('=')[0].Trim();

            if (!_parameters.TryGetValue(key, out string? value))
                return;

            _txtParameterKey.Text = key;
            _txtParameterValue.Text = value;
        }

        private void RefreshParameters()
        {
            _lstParameters.Items.Clear();

            foreach (KeyValuePair<string, string> parameter in _parameters.OrderBy(x => x.Key))
                _lstParameters.Items.Add($"{parameter.Key} = {parameter.Value}");
        }

        private void ClearParameterFields()
        {
            _txtParameterKey.Clear();
            _txtParameterValue.Clear();
            _lstParameters.ClearSelected();
        }

        private void ApplyPresetByRuleType()
        {
            if (!Enum.TryParse(_cbRuleType.Text, out ECxDocumentRuleType ruleType))
                return;

            Dictionary<string, string> preset = GetPresetParameters(ruleType);

            foreach (KeyValuePair<string, string> parameter in preset)
                _parameters[parameter.Key] = parameter.Value;

            RefreshParameters();
        }

        private Dictionary<string, string> GetPresetParameters(ECxDocumentRuleType ruleType)
        {
            return ruleType switch
            {
                ECxDocumentRuleType.NormalizeFileName => new Dictionary<string, string>
                {
                    ["removeAccents"] = "true",
                    ["replaceSpacesWith"] = "_",
                    ["toLowerCase"] = "true",
                    ["removeSpecialCharacters"] = "true"
                },

                ECxDocumentRuleType.RemoveExtraSpaces => new Dictionary<string, string>
                {
                    ["trimLines"] = "true",
                    ["collapseMultipleSpaces"] = "true"
                },

                ECxDocumentRuleType.ConvertToPdf => new Dictionary<string, string>
                {
                    ["quality"] = "high",
                    ["preserveLayout"] = "true"
                },

                ECxDocumentRuleType.ApplyWatermark => new Dictionary<string, string>
                {
                    ["text"] = "Cortex.Studio",
                    ["opacity"] = "0.25",
                    ["position"] = "center"
                },

                ECxDocumentRuleType.ApplyHeader => new Dictionary<string, string>
                {
                    ["text"] = "",
                    ["align"] = "center"
                },

                ECxDocumentRuleType.ApplyFooter => new Dictionary<string, string>
                {
                    ["text"] = "",
                    ["showPageNumber"] = "true"
                },

                _ => new Dictionary<string, string>()
            };
        }

        private static CxDocumentRule CreateEmptyRule()
        {
            return new CxDocumentRule
            {
                Name = string.Empty,
                Description = string.Empty,
                RuleType = ECxDocumentRuleType.NormalizeFileName,
                Enabled = true,
                Order = 1,
                Parameters = new Dictionary<string, string>()
            };
        }
    }
}
