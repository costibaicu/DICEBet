using System;
using System.Data;
using System.Windows.Forms;

namespace DICEBetControls
{
    public partial class ClasamentUC : UserControl
    {
        DataTable tabela = null;

        public ClasamentUC()
        {
            InitializeComponent();
        }

        public DataTable Tabela { get => tabela; set => tabela = value; }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (DataColumn coloana in tabela.Columns)
            {
                ColumnHeader header = new ColumnHeader();
                header.Text = coloana.ColumnName;
                header.Width = 150;
                listView1.Columns.Add(header);
            }
            foreach (DataRow linie in tabela.Rows)
            {
                ListViewItem item = new ListViewItem(linie[0].ToString());
                for (int i = 1; i < linie.ItemArray.Length; i++)
                    item.SubItems.Add(linie[i].ToString());
                listView1.Items.Add(item);
            }
        }
    }
}