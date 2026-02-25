namespace ArchivosXML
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
            dataGridViewXML = new DataGridView();
            dataGridViewPropiedades = new DataGridView();
            btnAbrir = new Button();
            btnCrear = new Button();
            btnRenombrar = new Button();
            btnEliminar = new Button();
            btnCopiar = new Button();
            btnMover = new Button();
            txtRutaArchivo = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnAgregarFila = new Button();
            btnModificarFila = new Button();
            btnEliminarFila = new Button();
            btnGuardarCambios = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewXML).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPropiedades).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewXML
            // 
            dataGridViewXML.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewXML.Location = new Point(12, 80);
            dataGridViewXML.Name = "dataGridViewXML";
            dataGridViewXML.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewXML.Size = new Size(776, 200);
            dataGridViewXML.TabIndex = 0;
            // 
            // dataGridViewPropiedades
            // 
            dataGridViewPropiedades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPropiedades.Location = new Point(12, 370);
            dataGridViewPropiedades.Name = "dataGridViewPropiedades";
            dataGridViewPropiedades.Size = new Size(776, 150);
            dataGridViewPropiedades.TabIndex = 1;
            // 
            // btnAbrir
            // 
            btnAbrir.Location = new Point(12, 560);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(95, 30);
            btnAbrir.TabIndex = 2;
            btnAbrir.Text = "Abrir XML";
            btnAbrir.UseVisualStyleBackColor = true;
            btnAbrir.Click += btnAbrir_Click;
            // 
            // btnCrear
            // 
            btnCrear.Location = new Point(113, 560);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(95, 30);
            btnCrear.TabIndex = 3;
            btnCrear.Text = "Crear XML";
            btnCrear.UseVisualStyleBackColor = true;
            btnCrear.Click += btnCrear_Click;
            // 
            // btnRenombrar
            // 
            btnRenombrar.Location = new Point(214, 560);
            btnRenombrar.Name = "btnRenombrar";
            btnRenombrar.Size = new Size(95, 30);
            btnRenombrar.TabIndex = 4;
            btnRenombrar.Text = "Renombrar";
            btnRenombrar.UseVisualStyleBackColor = true;
            btnRenombrar.Click += btnRenombrar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(315, 560);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(95, 30);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnCopiar
            // 
            btnCopiar.Location = new Point(416, 560);
            btnCopiar.Name = "btnCopiar";
            btnCopiar.Size = new Size(95, 30);
            btnCopiar.TabIndex = 6;
            btnCopiar.Text = "Copiar";
            btnCopiar.UseVisualStyleBackColor = true;
            btnCopiar.Click += btnCopiar_Click;
            // 
            // btnMover
            // 
            btnMover.Location = new Point(517, 560);
            btnMover.Name = "btnMover";
            btnMover.Size = new Size(95, 30);
            btnMover.TabIndex = 7;
            btnMover.Text = "Mover";
            btnMover.UseVisualStyleBackColor = true;
            btnMover.Click += btnMover_Click;
            // 
            // txtRutaArchivo
            // 
            txtRutaArchivo.Location = new Point(12, 45);
            txtRutaArchivo.Name = "txtRutaArchivo";
            txtRutaArchivo.ReadOnly = true;
            txtRutaArchivo.Size = new Size(776, 23);
            txtRutaArchivo.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(12, 20);
            label1.Name = "label1";
            label1.Size = new Size(101, 15);
            label1.TabIndex = 9;
            label1.Text = "Ruta del archivo:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(12, 340);
            label2.Name = "label2";
            label2.Size = new Size(144, 15);
            label2.TabIndex = 10;
            label2.Text = "Propiedades del archivo:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label3.Location = new Point(310, 0);
            label3.Name = "label3";
            label3.Size = new Size(180, 20);
            label3.TabIndex = 11;
            label3.Text = "Gestor de Archivos XML";
            // 
            // btnAgregarFila
            // 
            btnAgregarFila.BackColor = Color.LightGreen;
            btnAgregarFila.Location = new Point(12, 290);
            btnAgregarFila.Name = "btnAgregarFila";
            btnAgregarFila.Size = new Size(120, 35);
            btnAgregarFila.TabIndex = 12;
            btnAgregarFila.Text = "➕ Agregar Fila";
            btnAgregarFila.UseVisualStyleBackColor = false;
            btnAgregarFila.Click += btnAgregarFila_Click;
            // 
            // btnModificarFila
            // 
            btnModificarFila.BackColor = Color.LightBlue;
            btnModificarFila.Location = new Point(138, 290);
            btnModificarFila.Name = "btnModificarFila";
            btnModificarFila.Size = new Size(120, 35);
            btnModificarFila.TabIndex = 13;
            btnModificarFila.Text = "✏️ Modificar Fila";
            btnModificarFila.UseVisualStyleBackColor = false;
            btnModificarFila.Click += btnModificarFila_Click;
            // 
            // btnEliminarFila
            // 
            btnEliminarFila.BackColor = Color.LightCoral;
            btnEliminarFila.Location = new Point(264, 290);
            btnEliminarFila.Name = "btnEliminarFila";
            btnEliminarFila.Size = new Size(120, 35);
            btnEliminarFila.TabIndex = 14;
            btnEliminarFila.Text = "❌ Eliminar Fila";
            btnEliminarFila.UseVisualStyleBackColor = false;
            btnEliminarFila.Click += btnEliminarFila_Click;
            // 
            // btnGuardarCambios
            // 
            btnGuardarCambios.BackColor = Color.Gold;
            btnGuardarCambios.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardarCambios.Location = new Point(618, 290);
            btnGuardarCambios.Name = "btnGuardarCambios";
            btnGuardarCambios.Size = new Size(170, 35);
            btnGuardarCambios.TabIndex = 15;
            btnGuardarCambios.Text = "💾 Guardar Cambios";
            btnGuardarCambios.UseVisualStyleBackColor = false;
            btnGuardarCambios.Click += btnGuardarCambios_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 600);
            Controls.Add(btnGuardarCambios);
            Controls.Add(btnEliminarFila);
            Controls.Add(btnModificarFila);
            Controls.Add(btnAgregarFila);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtRutaArchivo);
            Controls.Add(btnMover);
            Controls.Add(btnCopiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnRenombrar);
            Controls.Add(btnCrear);
            Controls.Add(btnAbrir);
            Controls.Add(dataGridViewPropiedades);
            Controls.Add(dataGridViewXML);
            Name = "Form1";
            Text = "Procesamiento de Archivos XML";
            ((System.ComponentModel.ISupportInitialize)dataGridViewXML).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPropiedades).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewXML;
        private DataGridView dataGridViewPropiedades;
        private Button btnAbrir;
        private Button btnCrear;
        private Button btnRenombrar;
        private Button btnEliminar;
        private Button btnCopiar;
        private Button btnMover;
        private TextBox txtRutaArchivo;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnAgregarFila;
        private Button btnModificarFila;
        private Button btnEliminarFila;
        private Button btnGuardarCambios;
    }
}
