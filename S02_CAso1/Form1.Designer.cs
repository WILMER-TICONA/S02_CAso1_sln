namespace S02_CAso1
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
            this.lbldonacion = new System.Windows.Forms.Label();
            this.lblpresupuesto = new System.Windows.Forms.Label();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnBorrar = new System.Windows.Forms.Button();
            this.txtDonacion = new System.Windows.Forms.TextBox();
            this.txtR = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lbldonacion
            // 
            this.lbldonacion.AutoSize = true;
            this.lbldonacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lbldonacion.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lbldonacion.Location = new System.Drawing.Point(326, 26);
            this.lbldonacion.Name = "lbldonacion";
            this.lbldonacion.Size = new System.Drawing.Size(125, 16);
            this.lbldonacion.TabIndex = 0;
            this.lbldonacion.Text = "Donacion de dinero";
            // 
            // lblpresupuesto
            // 
            this.lblpresupuesto.AutoSize = true;
            this.lblpresupuesto.Location = new System.Drawing.Point(171, 82);
            this.lblpresupuesto.Name = "lblpresupuesto";
            this.lblpresupuesto.Size = new System.Drawing.Size(83, 16);
            this.lblpresupuesto.TabIndex = 1;
            this.lblpresupuesto.Text = "Presupuesto";
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(572, 75);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(75, 23);
            this.btnCalcular.TabIndex = 2;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // btnBorrar
            // 
            this.btnBorrar.Location = new System.Drawing.Point(572, 104);
            this.btnBorrar.Name = "btnBorrar";
            this.btnBorrar.Size = new System.Drawing.Size(75, 23);
            this.btnBorrar.TabIndex = 3;
            this.btnBorrar.Text = "Borrar";
            this.btnBorrar.UseVisualStyleBackColor = true;
            // 
            // txtDonacion
            // 
            this.txtDonacion.Location = new System.Drawing.Point(299, 75);
            this.txtDonacion.Multiline = true;
            this.txtDonacion.Name = "txtDonacion";
            this.txtDonacion.Size = new System.Drawing.Size(174, 22);
            this.txtDonacion.TabIndex = 4;
            // 
            // txtR
            // 
            this.txtR.Location = new System.Drawing.Point(219, 145);
            this.txtR.Multiline = true;
            this.txtR.Name = "txtR";
            this.txtR.Size = new System.Drawing.Size(330, 113);
            this.txtR.TabIndex = 5;
            this.txtR.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtR);
            this.Controls.Add(this.txtDonacion);
            this.Controls.Add(this.btnBorrar);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.lblpresupuesto);
            this.Controls.Add(this.lbldonacion);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbldonacion;
        private System.Windows.Forms.Label lblpresupuesto;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnBorrar;
        private System.Windows.Forms.TextBox txtDonacion;
        private System.Windows.Forms.TextBox txtR;
    }
}

