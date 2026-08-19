namespace Practico2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            LDni = new Label();
            LNombre = new Label();
            LApellido = new Label();
            LNya = new Label();
            LModificar = new Label();
            TGuardar = new Button();
            TEliminar = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            panel1 = new Panel();
            CBTmastercard = new CheckBox();
            CBTvisa = new CheckBox();
            CBTnaranja = new CheckBox();
            LTarjetas = new Label();
            textBox4 = new TextBox();
            LTelefono = new Label();
            LTitulo = new Label();
            pictureBox1 = new PictureBox();
            RBvaron = new RadioButton();
            RBmujer = new RadioButton();
            BSalir = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // LDni
            // 
            LDni.AutoSize = true;
            LDni.Location = new Point(16, 63);
            LDni.Name = "LDni";
            LDni.Size = new Size(41, 20);
            LDni.TabIndex = 0;
            LDni.Text = "*DNI";
            LDni.Click += label1_Click;
            // 
            // LNombre
            // 
            LNombre.AutoSize = true;
            LNombre.Location = new Point(16, 155);
            LNombre.Name = "LNombre";
            LNombre.Size = new Size(70, 20);
            LNombre.TabIndex = 1;
            LNombre.Text = "*Nombre";
            LNombre.TextAlign = ContentAlignment.TopCenter;
            // 
            // LApellido
            // 
            LApellido.AutoSize = true;
            LApellido.Location = new Point(14, 109);
            LApellido.Name = "LApellido";
            LApellido.Size = new Size(72, 20);
            LApellido.TabIndex = 2;
            LApellido.Text = "*Apellido";
            LApellido.Click += label3_Click;
            // 
            // LNya
            // 
            LNya.AutoSize = true;
            LNya.Location = new Point(3, 18);
            LNya.Name = "LNya";
            LNya.Size = new Size(143, 20);
            LNya.TabIndex = 3;
            LNya.Text = "Nombre y Apellido: ";
            // 
            // LModificar
            // 
            LModificar.AutoSize = true;
            LModificar.BackColor = SystemColors.GradientActiveCaption;
            LModificar.ForeColor = Color.Crimson;
            LModificar.Location = new Point(152, 18);
            LModificar.Name = "LModificar";
            LModificar.Size = new Size(73, 20);
            LModificar.TabIndex = 4;
            LModificar.Text = "Modificar";
            // 
            // TGuardar
            // 
            TGuardar.Image = (Image)resources.GetObject("TGuardar.Image");
            TGuardar.ImageAlign = ContentAlignment.MiddleLeft;
            TGuardar.Location = new Point(46, 485);
            TGuardar.Name = "TGuardar";
            TGuardar.Size = new Size(143, 50);
            TGuardar.TabIndex = 5;
            TGuardar.Text = "Guardar";
            TGuardar.UseVisualStyleBackColor = true;
            TGuardar.Click += TGuardar_Click;
            // 
            // TEliminar
            // 
            TEliminar.Image = (Image)resources.GetObject("TEliminar.Image");
            TEliminar.ImageAlign = ContentAlignment.MiddleLeft;
            TEliminar.Location = new Point(250, 485);
            TEliminar.Name = "TEliminar";
            TEliminar.Size = new Size(144, 50);
            TEliminar.TabIndex = 6;
            TEliminar.Text = "Eliminar";
            TEliminar.UseVisualStyleBackColor = true;
            TEliminar.Click += TEliminar_Click;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.Menu;
            textBox1.Location = new Point(98, 60);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(148, 27);
            textBox1.TabIndex = 7;
            textBox1.KeyPress += textBox1_KeyPress;
            // 
            // textBox2
            // 
            textBox2.BackColor = SystemColors.Menu;
            textBox2.Location = new Point(98, 106);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(148, 27);
            textBox2.TabIndex = 8;
            // 
            // textBox3
            // 
            textBox3.BackColor = SystemColors.Menu;
            textBox3.Location = new Point(98, 148);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(148, 27);
            textBox3.TabIndex = 9;
            textBox3.KeyPress += textBox3_KeyPress;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientActiveCaption;
            panel1.Controls.Add(CBTmastercard);
            panel1.Controls.Add(CBTvisa);
            panel1.Controls.Add(CBTnaranja);
            panel1.Controls.Add(LTarjetas);
            panel1.Controls.Add(textBox4);
            panel1.Controls.Add(LTelefono);
            panel1.Controls.Add(LDni);
            panel1.Controls.Add(textBox3);
            panel1.Controls.Add(LApellido);
            panel1.Controls.Add(LModificar);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(LNya);
            panel1.Controls.Add(LNombre);
            panel1.Controls.Add(textBox1);
            panel1.Location = new Point(46, 69);
            panel1.Name = "panel1";
            panel1.Size = new Size(298, 384);
            panel1.TabIndex = 10;
            panel1.Paint += panel1_Paint;
            // 
            // CBTmastercard
            // 
            CBTmastercard.AutoSize = true;
            CBTmastercard.Location = new Point(152, 306);
            CBTmastercard.Name = "CBTmastercard";
            CBTmastercard.Size = new Size(105, 24);
            CBTmastercard.TabIndex = 15;
            CBTmastercard.Text = "Mastercard";
            CBTmastercard.UseVisualStyleBackColor = true;
            // 
            // CBTvisa
            // 
            CBTvisa.AutoSize = true;
            CBTvisa.Location = new Point(152, 276);
            CBTvisa.Name = "CBTvisa";
            CBTvisa.Size = new Size(58, 24);
            CBTvisa.TabIndex = 14;
            CBTvisa.Text = "Visa";
            CBTvisa.UseVisualStyleBackColor = true;
            CBTvisa.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // CBTnaranja
            // 
            CBTnaranja.AutoSize = true;
            CBTnaranja.Location = new Point(152, 246);
            CBTnaranja.Name = "CBTnaranja";
            CBTnaranja.Size = new Size(83, 24);
            CBTnaranja.TabIndex = 13;
            CBTnaranja.Text = "Naranja";
            CBTnaranja.UseVisualStyleBackColor = true;
            // 
            // LTarjetas
            // 
            LTarjetas.AutoSize = true;
            LTarjetas.Location = new Point(16, 246);
            LTarjetas.Name = "LTarjetas";
            LTarjetas.Size = new Size(134, 20);
            LTarjetas.TabIndex = 12;
            LTarjetas.Text = "Tarjetas de credito:";
            // 
            // textBox4
            // 
            textBox4.BackColor = SystemColors.Menu;
            textBox4.Location = new Point(98, 194);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(148, 27);
            textBox4.TabIndex = 11;
            // 
            // LTelefono
            // 
            LTelefono.AutoSize = true;
            LTelefono.Location = new Point(16, 201);
            LTelefono.Name = "LTelefono";
            LTelefono.Size = new Size(67, 20);
            LTelefono.TabIndex = 10;
            LTelefono.Text = "Telefono";
            // 
            // LTitulo
            // 
            LTitulo.AutoSize = true;
            LTitulo.Font = new Font("Tw Cen MT", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LTitulo.ForeColor = SystemColors.Highlight;
            LTitulo.Location = new Point(226, 15);
            LTitulo.Name = "LTitulo";
            LTitulo.Size = new Size(216, 39);
            LTitulo.TabIndex = 11;
            LTitulo.Text = "Nuevo Cliente";
            LTitulo.Click += label1_Click_1;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(490, 145);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(70, 75);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            pictureBox1.Click += TGuardar_Click;
            // 
            // RBvaron
            // 
            RBvaron.AutoSize = true;
            RBvaron.Location = new Point(427, 244);
            RBvaron.Name = "RBvaron";
            RBvaron.Size = new Size(68, 24);
            RBvaron.TabIndex = 13;
            RBvaron.TabStop = true;
            RBvaron.Text = "Varon";
            RBvaron.UseVisualStyleBackColor = true;
            RBvaron.CheckedChanged += RBvaron_CheckedChanged;
            // 
            // RBmujer
            // 
            RBmujer.AutoSize = true;
            RBmujer.Location = new Point(545, 244);
            RBmujer.Name = "RBmujer";
            RBmujer.Size = new Size(68, 24);
            RBmujer.TabIndex = 14;
            RBmujer.TabStop = true;
            RBmujer.Text = "Mujer";
            RBmujer.UseVisualStyleBackColor = true;
            RBmujer.CheckedChanged += RBmujer_CheckedChanged;
            // 
            // BSalir
            // 
            BSalir.Image = Properties.Resources.cerrar_sesion;
            BSalir.ImageAlign = ContentAlignment.MiddleRight;
            BSalir.Location = new Point(504, 488);
            BSalir.Name = "BSalir";
            BSalir.Size = new Size(94, 47);
            BSalir.TabIndex = 15;
            BSalir.Text = "Salir";
            BSalir.TextAlign = ContentAlignment.MiddleLeft;
            BSalir.UseVisualStyleBackColor = true;
            BSalir.Click += BSalir_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(694, 583);
            Controls.Add(BSalir);
            Controls.Add(RBmujer);
            Controls.Add(RBvaron);
            Controls.Add(pictureBox1);
            Controls.Add(LTitulo);
            Controls.Add(panel1);
            Controls.Add(TEliminar);
            Controls.Add(TGuardar);
            Name = "Form1";
            Text = "Pequeño Formulario";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LDni;
        private Label LNombre;
        private Label LApellido;
        private Label LNya;
        private Label LModificar;
        private Button TGuardar;
        private Button TEliminar;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Panel panel1;
        private Label LTitulo;
        private Label LTelefono;
        private TextBox textBox4;
        private Label LTarjetas;
        private CheckBox CBTvisa;
        private CheckBox CBTnaranja;
        private CheckBox CBTmastercard;
        private PictureBox pictureBox1;
        private RadioButton RBvaron;
        private RadioButton RBmujer;
        private Button BSalir;
    }
}
