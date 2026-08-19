namespace Practico2
{
    public partial class Form1 : Form
    {


        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }


        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }

        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void TGuardar_Click(object sender, EventArgs e)
        {
            DialogResult ask;
            DialogResult resp;
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "")
            {
                MessageBox.Show("Debe Completar todos los campos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                ask = MessageBox.Show(
                      "Seguro que desea insertar un nuevo Cliente?",
                      "Confirmar Insercion",
                     MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (ask == DialogResult.Yes)
                {
                    LModificar.Text = textBox2.Text + " " + textBox3.Text;
                    resp = MessageBox.Show(
                    "El cliente: " + textBox3.Text + " " + textBox2.Text + " se insertó correctamente",
                    "Inserción correcta",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                }
            }

        }

        private void TEliminar_Click(object sender, EventArgs e)
        {
            DialogResult ask;
            ask = MessageBox.Show(
                    "Esta a punto de eliminar el cliente:" +
                    " " + textBox2.Text + " " + textBox3.Text,
                     "Confirmar Insercion",
                    MessageBoxButtons.YesNo,
                   MessageBoxIcon.Exclamation);

            if (ask == DialogResult.Yes)
            {
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();

                MessageBox.Show(
                    "El cliente: " + textBox3.Text + " " + textBox2.Text + " se elimino correctamente",
                    "eliminacion correcta",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
    }
}
