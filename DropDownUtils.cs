using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.XtraEditors;
using System.Windows.Forms;


namespace ImaginaSoft.Utils
{
    public static class DropDownUtils
    {
        public static string DROPDOWN_NULLTEXT = "[Seleccionar]";
        public static string DROPDOWN_NULLTEXT_SEMMEDICO = "[Sem Médico]";
        public static string DROPDOWN_NULLTEXT_SEMPACIENTE = "[Sem Paciente]";
        public static string DROPDOWN_NULLTEXT_SEMMOTIVO = "[Sem Motivo]";
        public static string DROPDOWN_NULLTEXT_SELECCIONECRITERIO = "[Seleccione Critério]";


        public static void InitDropDown(DevExpress.XtraEditors.LookUpEdit dropdown, System.Collections.IList source, string displayMember, string valueMember, string nullText)
        {
            InitDropDown(dropdown, source, displayMember, string.Empty, valueMember, nullText);
        }

        //public static void InitDropDown(DevExpress.XtraEditors.LookUpEdit dropdown, System.Collections.IList source, string displayMember, string caption, string valueMember, string nullText)
        //{
        //    dropdown.Properties.ValueMember = valueMember;
        //    if (!string.IsNullOrEmpty(nullText))
        //        dropdown.Properties.NullText = nullText;
        //    //else
        //    //    dropdown.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;


        //    string[] _displaymember = displayMember.Split(',');
        //    string[] _caption = caption.Split(',');

        //    dropdown.Properties.DisplayMember = _displaymember[0];

        //    System.Windows.Forms.BindingSource _source = new System.Windows.Forms.BindingSource(source, null);


        //    dropdown.Properties.DataSource = _source;// new System.Windows.Forms.BindingSource(source, null);

        //    // Add two columns to the dropdown.
        //    dropdown.Properties.Columns.Clear();
        //    DevExpress.XtraEditors.Controls.LookUpColumnInfoCollection coll = dropdown.Properties.Columns;
        //    int idx = 0;
        //    foreach (string col in _displaymember)
        //    {
        //        if (!string.IsNullOrEmpty(caption))
        //            coll.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo(col, 0, _caption[idx]));
        //        else
        //            coll.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo(col, 0));

        //        idx++;
        //    }
        //    dropdown.Properties.BestFit();



        //    // Enable auto completion search mode.
        //    //dropdown.Properties.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoComplete;
        //    // Specify the column against which to perform the search.
        //    dropdown.Properties.AutoSearchColumnIndex = 0;
        //    dropdown.Properties.ForceInitialize();
        //}


        public static void InitDropDown(DevExpress.XtraEditors.LookUpEdit dropdown, System.Collections.IList source, string displayMember, string caption, string valueMember, string nullText)
        {
            InitDropDown(dropdown, source, displayMember, caption, valueMember, nullText, false);
        }

        public static void InitDropDown(DevExpress.XtraEditors.LookUpEdit dropdown, System.Collections.IList source, string displayMember, string caption, string valueMember, string nullText, bool AddNullValue)
        {
            InitDropDown(dropdown, source, displayMember, caption, valueMember, nullText, AddNullValue, string.Empty);
        }

        public static void InitDropDown(DevExpress.XtraEditors.LookUpEdit dropdown, System.Collections.IList source, string displayMember, string caption, string valueMember, string nullText, bool AddNullValue, string TextNullValue)
        {
            dropdown.Properties.ValueMember = valueMember;
            if (!string.IsNullOrEmpty(nullText))
                dropdown.Properties.NullText = nullText;
            //else
            //    dropdown.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;


            string[] _displaymember = displayMember.Split(',');
            string[] _caption = caption.Split(',');

            dropdown.Properties.DisplayMember = _displaymember[0];

            if (AddNullValue)
                InsereValorVazio(ref source, displayMember, valueMember, TextNullValue);

            System.Windows.Forms.BindingSource _source = new System.Windows.Forms.BindingSource(source, null);


            dropdown.Properties.DataSource = _source;// new System.Windows.Forms.BindingSource(source, null);

            // Add two columns to the dropdown.
            dropdown.Properties.Columns.Clear();
            DevExpress.XtraEditors.Controls.LookUpColumnInfoCollection coll = dropdown.Properties.Columns;
            int idx = 0;
            foreach (string col in _displaymember)
            {
                if (!string.IsNullOrEmpty(caption))
                    coll.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo(col, 0, _caption[idx]));
                else
                    coll.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo(col, 0));

                idx++;
            }
            dropdown.Properties.BestFit();



            // Enable auto completion search mode.
            //dropdown.Properties.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoComplete;
            // Specify the column against which to perform the search.
            dropdown.Properties.AutoSearchColumnIndex = 0;
            dropdown.Properties.ForceInitialize();
        }

        private static void InsereValorVazio(ref System.Collections.IList source, string displayMember, string valueMember, string TextNullValue)
        {

            if (source.Count > 0)
            {
                try
                {
                    object frstobj = source[0];

                    object emptyObj = GetNewObject(frstobj.GetType());

                    System.Reflection.PropertyInfo propertyInfoDisplayMember = emptyObj.GetType().GetProperty(displayMember);
                    if (string.IsNullOrEmpty(TextNullValue))
                        propertyInfoDisplayMember.SetValue(emptyObj, "Todos", null);
                    else
                        propertyInfoDisplayMember.SetValue(emptyObj, TextNullValue, null);

                    System.Reflection.PropertyInfo propertyInfoValueMember = emptyObj.GetType().GetProperty(valueMember);
                    if (propertyInfoValueMember.PropertyType == typeof(System.String))
                        propertyInfoValueMember.SetValue(emptyObj, "-1", null);
                    else
                        propertyInfoValueMember.SetValue(emptyObj, -1, null);

                    source.Insert(0, emptyObj);
                }
                catch (Exception e)
                {
                    int i = 0;
                }
            }
        }


        public static void InitDropDown(DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit dropdown, System.Collections.IList source, string displayMember, string valueMember, string nullText, int DisplayMemberIdex)
        {
            InitDropDown(dropdown, source, displayMember, string.Empty, valueMember, nullText, DisplayMemberIdex);
        }



        public static void InitDropDown(DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit dropdown, System.Collections.IList source, string displayMember, string valueMember, string nullText)
        {
            InitDropDown(dropdown, source, displayMember, string.Empty, valueMember, nullText, 0);
        }

        public static void InitDropDown(DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit dropdown, System.Collections.IList source, string displayMember, string caption, string valueMember, string nullText)
        {
            InitDropDown(dropdown, source, displayMember, caption, valueMember, nullText, 0);
        }

        public static void InitDropDown(DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit dropdown, System.Collections.IList source, string displayMember, string caption, string valueMember, string nullText, int DisplayMemberIdex)
        {



            //else
            //    dropdown.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;


            string[] _displaymember = displayMember.Split(',');
            string[] _caption = caption.Split(',');

            dropdown.Properties.DisplayMember = _displaymember[DisplayMemberIdex];

            //dropdown.Properties.ValueMember = valueMember;

            dropdown.Properties.DataSource = null;
            dropdown.Properties.DataSource = new System.Windows.Forms.BindingSource(source, null);

            if (!string.IsNullOrEmpty(nullText))
                dropdown.Properties.NullText = nullText;

            // Add two columns to the dropdown.
            dropdown.Properties.Columns.Clear();
            DevExpress.XtraEditors.Controls.LookUpColumnInfoCollection coll = dropdown.Properties.Columns;
            int idx = 0;
            foreach (string col in _displaymember)
            {
                if (!string.IsNullOrEmpty(caption))
                    coll.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo(col, 0, _caption[idx]));
                else
                    coll.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo(col, 0));

                idx++;
            }
            //dropdown.BestFit();

            // Enable auto completion search mode.
            //dropdown.Properties.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoComplete;
            // Specify the column against which to perform the search.
            //dropdown.Properties.AutoSearchColumnIndex = 0;
            dropdown.ForceInitialize();
        }


        public static void InitDropDown(DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit dropdown, System.Collections.IList source, string displayMember, string valueMember, string nullText)
        {
            //dropdown.ValueMember = valueMember;
            dropdown.DisplayMember = displayMember;
            dropdown.DataSource = new BindingSource(source, "");

        }


        public static object GetNewObject(Type t)
        {
            try
            {
                return t.GetConstructor(new Type[] { }).Invoke(new object[] { });
            }
            catch
            {
                return null;
            }
        }

        //extentions 

        public static object GetSelectedItem(this DevExpress.XtraEditors.LookUpEdit cbo)
        {
            return cbo.Properties.GetDataSourceRowByKeyValue(cbo.EditValue);
        }

        public static object GetSelectedValue(this DevExpress.XtraEditors.LookUpEdit cbo)
        {
            return cbo.EditValue;
        }

        public static void Select(this DevExpress.XtraEditors.LookUpEdit cbo, int index)
        {
            cbo.EditValue = cbo.Properties.GetDataSourceValue(cbo.Properties.ValueMember, index);
        }


    }
}
