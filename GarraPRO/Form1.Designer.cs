namespace GarraPRO
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblOperador = new System.Windows.Forms.Label();
            this.tbOperador = new System.Windows.Forms.TextBox();
            this.btnRegistrarOperador = new System.Windows.Forms.Button();
            this.gbOperador = new System.Windows.Forms.GroupBox();
            this.gbObjeto = new System.Windows.Forms.GroupBox();
            this.btnRegistrarObjeto = new System.Windows.Forms.Button();
            this.tbObjeto = new System.Windows.Forms.TextBox();
            this.lblObjeto = new System.Windows.Forms.Label();
            this.gbGarra = new System.Windows.Forms.GroupBox();
            this.btnabrirocerrarpinza = new System.Windows.Forms.Button();
            this.btnbasederecha = new System.Windows.Forms.Button();
            this.btnbaseizquierda = new System.Windows.Forms.Button();
            this.btnbajarantebrazo = new System.Windows.Forms.Button();
            this.btnAbrirGarra = new System.Windows.Forms.Button();
            this.btnsubirantebrazo = new System.Windows.Forms.Button();
            this.lblEstado = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.gbOperador.SuspendLayout();
            this.gbObjeto.SuspendLayout();
            this.gbGarra.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pictureBox1.Image = global::GarraPRO.Properties.Resources.robot;
            this.pictureBox1.Location = new System.Drawing.Point(125, 234);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(353, 295);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // lblOperador
            // 
            this.lblOperador.AutoSize = true;
            this.lblOperador.BackColor = System.Drawing.Color.White;
            this.lblOperador.Location = new System.Drawing.Point(75, 36);
            this.lblOperador.Name = "lblOperador";
            this.lblOperador.Size = new System.Drawing.Size(93, 23);
            this.lblOperador.TabIndex = 1;
            this.lblOperador.Text = "Operador:";
            // 
            // tbOperador
            // 
            this.tbOperador.Location = new System.Drawing.Point(213, 30);
            this.tbOperador.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbOperador.Name = "tbOperador";
            this.tbOperador.Size = new System.Drawing.Size(244, 30);
            this.tbOperador.TabIndex = 2;
            // 
            // btnRegistrarOperador
            // 
            this.btnRegistrarOperador.Location = new System.Drawing.Point(269, 89);
            this.btnRegistrarOperador.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnRegistrarOperador.Name = "btnRegistrarOperador";
            this.btnRegistrarOperador.Size = new System.Drawing.Size(121, 34);
            this.btnRegistrarOperador.TabIndex = 3;
            this.btnRegistrarOperador.Text = "Registrar operador";
            this.btnRegistrarOperador.UseVisualStyleBackColor = true;
            this.btnRegistrarOperador.Click += new System.EventHandler(this.btnRegistrarOperador_Click);
            // 
            // gbOperador
            // 
            this.gbOperador.Controls.Add(this.btnRegistrarOperador);
            this.gbOperador.Controls.Add(this.lblOperador);
            this.gbOperador.Controls.Add(this.tbOperador);
            this.gbOperador.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbOperador.Location = new System.Drawing.Point(703, 53);
            this.gbOperador.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gbOperador.Name = "gbOperador";
            this.gbOperador.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gbOperador.Size = new System.Drawing.Size(477, 151);
            this.gbOperador.TabIndex = 4;
            this.gbOperador.TabStop = false;
            // 
            // gbObjeto
            // 
            this.gbObjeto.Controls.Add(this.btnRegistrarObjeto);
            this.gbObjeto.Controls.Add(this.tbObjeto);
            this.gbObjeto.Controls.Add(this.lblObjeto);
            this.gbObjeto.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbObjeto.Location = new System.Drawing.Point(703, 234);
            this.gbObjeto.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gbObjeto.Name = "gbObjeto";
            this.gbObjeto.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gbObjeto.Size = new System.Drawing.Size(477, 154);
            this.gbObjeto.TabIndex = 5;
            this.gbObjeto.TabStop = false;
            // 
            // btnRegistrarObjeto
            // 
            this.btnRegistrarObjeto.Location = new System.Drawing.Point(269, 86);
            this.btnRegistrarObjeto.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnRegistrarObjeto.Name = "btnRegistrarObjeto";
            this.btnRegistrarObjeto.Size = new System.Drawing.Size(121, 42);
            this.btnRegistrarObjeto.TabIndex = 2;
            this.btnRegistrarObjeto.Text = "Registrar objeto";
            this.btnRegistrarObjeto.UseVisualStyleBackColor = true;
            this.btnRegistrarObjeto.Click += new System.EventHandler(this.btnRegistrarObjeto_Click);
            // 
            // tbObjeto
            // 
            this.tbObjeto.Location = new System.Drawing.Point(213, 39);
            this.tbObjeto.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbObjeto.Name = "tbObjeto";
            this.tbObjeto.Size = new System.Drawing.Size(225, 30);
            this.tbObjeto.TabIndex = 1;
            // 
            // lblObjeto
            // 
            this.lblObjeto.AutoSize = true;
            this.lblObjeto.BackColor = System.Drawing.Color.White;
            this.lblObjeto.Location = new System.Drawing.Point(20, 43);
            this.lblObjeto.Name = "lblObjeto";
            this.lblObjeto.Size = new System.Drawing.Size(168, 23);
            this.lblObjeto.TabIndex = 0;
            this.lblObjeto.Text = "Nombre del objeto:";
            // 
            // gbGarra
            // 
            this.gbGarra.Controls.Add(this.btnabrirocerrarpinza);
            this.gbGarra.Controls.Add(this.btnbasederecha);
            this.gbGarra.Controls.Add(this.btnbaseizquierda);
            this.gbGarra.Controls.Add(this.btnbajarantebrazo);
            this.gbGarra.Controls.Add(this.btnAbrirGarra);
            this.gbGarra.Controls.Add(this.btnsubirantebrazo);
            this.gbGarra.Controls.Add(this.lblEstado);
            this.gbGarra.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbGarra.Location = new System.Drawing.Point(703, 409);
            this.gbGarra.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gbGarra.Name = "gbGarra";
            this.gbGarra.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gbGarra.Size = new System.Drawing.Size(477, 278);
            this.gbGarra.TabIndex = 6;
            this.gbGarra.TabStop = false;
            // 
            // btnabrirocerrarpinza
            // 
            this.btnabrirocerrarpinza.Location = new System.Drawing.Point(165, 133);
            this.btnabrirocerrarpinza.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnabrirocerrarpinza.Name = "btnabrirocerrarpinza";
            this.btnabrirocerrarpinza.Size = new System.Drawing.Size(148, 62);
            this.btnabrirocerrarpinza.TabIndex = 6;
            this.btnabrirocerrarpinza.Text = "Cerrada";
            this.btnabrirocerrarpinza.UseVisualStyleBackColor = true;
            this.btnabrirocerrarpinza.Click += new System.EventHandler(this.btnabrirocerrarpinza_Click);
            // 
            // btnbasederecha
            // 
            this.btnbasederecha.Location = new System.Drawing.Point(319, 133);
            this.btnbasederecha.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnbasederecha.Name = "btnbasederecha";
            this.btnbasederecha.Size = new System.Drawing.Size(148, 62);
            this.btnbasederecha.TabIndex = 5;
            this.btnbasederecha.Text = "derecha";
            this.btnbasederecha.UseVisualStyleBackColor = true;
            this.btnbasederecha.Click += new System.EventHandler(this.btnbasederecha_Click);
            // 
            // btnbaseizquierda
            // 
            this.btnbaseizquierda.Location = new System.Drawing.Point(12, 133);
            this.btnbaseizquierda.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnbaseizquierda.Name = "btnbaseizquierda";
            this.btnbaseizquierda.Size = new System.Drawing.Size(148, 62);
            this.btnbaseizquierda.TabIndex = 4;
            this.btnbaseizquierda.Text = "izquierda";
            this.btnbaseizquierda.UseVisualStyleBackColor = true;
            this.btnbaseizquierda.Click += new System.EventHandler(this.btnbaseizquierda_Click);
            // 
            // btnbajarantebrazo
            // 
            this.btnbajarantebrazo.Location = new System.Drawing.Point(165, 199);
            this.btnbajarantebrazo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnbajarantebrazo.Name = "btnbajarantebrazo";
            this.btnbajarantebrazo.Size = new System.Drawing.Size(148, 62);
            this.btnbajarantebrazo.TabIndex = 3;
            this.btnbajarantebrazo.Text = "bajar";
            this.btnbajarantebrazo.UseVisualStyleBackColor = true;
            this.btnbajarantebrazo.Click += new System.EventHandler(this.btnbajarantebrazo_Click);
            // 
            // btnAbrirGarra
            // 
            this.btnAbrirGarra.Location = new System.Drawing.Point(319, 66);
            this.btnAbrirGarra.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAbrirGarra.Name = "btnAbrirGarra";
            this.btnAbrirGarra.Size = new System.Drawing.Size(148, 62);
            this.btnAbrirGarra.TabIndex = 2;
            this.btnAbrirGarra.Text = "Activar ciclo";
            this.btnAbrirGarra.UseVisualStyleBackColor = true;
            this.btnAbrirGarra.Click += new System.EventHandler(this.btnAbrirGarra_Click);
            // 
            // btnsubirantebrazo
            // 
            this.btnsubirantebrazo.Location = new System.Drawing.Point(165, 66);
            this.btnsubirantebrazo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnsubirantebrazo.Name = "btnsubirantebrazo";
            this.btnsubirantebrazo.Size = new System.Drawing.Size(148, 62);
            this.btnsubirantebrazo.TabIndex = 1;
            this.btnsubirantebrazo.Text = "subir";
            this.btnsubirantebrazo.UseVisualStyleBackColor = true;
            this.btnsubirantebrazo.Click += new System.EventHandler(this.btnCerrarGarra_Click);
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblEstado.Location = new System.Drawing.Point(148, 26);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(167, 28);
            this.lblEstado.TabIndex = 0;
            this.lblEstado.Text = "Panel de control";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1259, 753);
            this.Controls.Add(this.gbGarra);
            this.Controls.Add(this.gbObjeto);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.gbOperador);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.gbOperador.ResumeLayout(false);
            this.gbOperador.PerformLayout();
            this.gbObjeto.ResumeLayout(false);
            this.gbObjeto.PerformLayout();
            this.gbGarra.ResumeLayout(false);
            this.gbGarra.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblOperador;
        private System.Windows.Forms.TextBox tbOperador;
        private System.Windows.Forms.Button btnRegistrarOperador;
        private System.Windows.Forms.GroupBox gbOperador;
        private System.Windows.Forms.GroupBox gbObjeto;
        private System.Windows.Forms.Button btnRegistrarObjeto;
        private System.Windows.Forms.TextBox tbObjeto;
        private System.Windows.Forms.Label lblObjeto;
        private System.Windows.Forms.GroupBox gbGarra;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Button btnAbrirGarra;
        private System.Windows.Forms.Button btnsubirantebrazo;
        private System.Windows.Forms.Button btnbajarantebrazo;
        private System.Windows.Forms.Button btnbasederecha;
        private System.Windows.Forms.Button btnbaseizquierda;
        private System.Windows.Forms.Button btnabrirocerrarpinza;
    }
}

