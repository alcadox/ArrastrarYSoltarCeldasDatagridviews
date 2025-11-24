using System.Drawing;
using System.Windows.Forms;

namespace ArrastrarYSoltarCeldasDatagridviews
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            rellenarDatosDataGridView();
            dataGridView1.AllowDrop = true;
            dataGridView2.AllowDrop = true;
        }

        private void rellenarDatosDataGridView()
        {
            dataGridView1.Rows.Add("Elemento 1", "Elemento 2", "Elemento 3");
            dataGridView1.Rows.Add("Elemento 4", "Elemento 5", "Elemento 6");
            dataGridView1.Rows.Add("Elemento 7", "Elemento 8", "Elemento 9");
        }

        private void dataGridView1_MouseDown(object sender, MouseEventArgs e)
        {
            // Iniciar la operación de arrastrar
            DataGridView dgv = sender as DataGridView;
            // Obtener la celda en la posición del ratón
            var hit = dgv.HitTest(e.X, e.Y);
            // Verificar que se ha hecho clic en una celda válida
            if (hit.Type == DataGridViewHitTestType.Cell)
            {
                // Obtener el valor de la celda
                var celda = dgv[hit.ColumnIndex, hit.RowIndex];

                // Iniciar el arrastre con el valor de la celda
                if (celda.Value != null)
                {
                    dgv.DoDragDrop(celda.Value.ToString(), DragDropEffects.Copy);
                }
            }

        }

        private void dataGridView2_MouseDown(object sender, MouseEventArgs e)
        {
            // Iniciar la operación de arrastrar
            DataGridView dgv = sender as DataGridView;
            // Obtener la celda en la posición del ratón
            var hit = dgv.HitTest(e.X, e.Y);
            // Verificar que se ha hecho clic en una celda válida
            if (hit.Type == DataGridViewHitTestType.Cell)
            {
                // Obtener el valor de la celda
                var celda = dgv[hit.ColumnIndex, hit.RowIndex];

                // Iniciar el arrastre con el valor de la celda
                if (celda.Value != null)
                {
                    dgv.DoDragDrop(celda.Value.ToString(), DragDropEffects.Copy);
                }
            }
        }

        private void dataGridView2_DragEnter(object sender, DragEventArgs e)
        {
            // Verificar que el dato arrastrado es de tipo texto
            if (e.Data.GetDataPresent(DataFormats.Text))
            {
                // Permitir la operación de arrastrar
                e.Effect = DragDropEffects.Copy;
            }
        }

        private void dataGridView2_DragDrop(object sender, DragEventArgs e)
        {
            // Obtener la posición del ratón relativa al DataGridView
            var dgv = sender as DataGridView;
            // Convertir las coordenadas de pantalla a coordenadas del DataGridView
            Point p = dgv.PointToClient(new Point(e.X, e.Y));
            // Obtener la celda en la posición del ratón
            var hit = dgv.HitTest(p.X, p.Y);

            // Verificar que se ha soltado sobre una celda válida
            if (hit.Type == DataGridViewHitTestType.Cell)
            {
                // Asignar el valor arrastrado a la celda
                dgv[hit.ColumnIndex, hit.RowIndex].Value = e.Data.GetData(DataFormats.Text);
            }
        }

        private void dataGridView1_DragDrop(object sender, DragEventArgs e)
        {
            // Obtener la posición del ratón relativa al DataGridView
            var dgv = sender as DataGridView;
            // Convertir las coordenadas de pantalla a coordenadas del DataGridView
            Point p = dgv.PointToClient(new Point(e.X, e.Y));
            // Obtener la celda en la posición del ratón
            var hit = dgv.HitTest(p.X, p.Y);

            // Verificar que se ha soltado sobre una celda válida
            if (hit.Type == DataGridViewHitTestType.Cell)
            {
                // Asignar el valor arrastrado a la celda
                dgv[hit.ColumnIndex, hit.RowIndex].Value = e.Data.GetData(DataFormats.Text);
            }
        }

        private void dataGridView1_DragEnter(object sender, DragEventArgs e)
        {
            // Verificar que el dato arrastrado es de tipo texto
            if (e.Data.GetDataPresent(DataFormats.Text))
            {
                // Permitir la operación de arrastrar
                e.Effect = DragDropEffects.Copy;
            }
        }
    }
}
