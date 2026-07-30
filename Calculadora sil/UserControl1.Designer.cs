using System;

namespace Calculadora_sil
{
    partial class UserControl1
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

        #region Código generado por el Diseñador de componentes

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.ingresar = new System.Windows.Forms.Button();
            this.textuser1 = new System.Windows.Forms.TextBox();
            this.txtconclave = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // ingresar
            // 
            this.ingresar.AccessibleName = "";
            this.ingresar.Location = new System.Drawing.Point(308, 215);
            this.ingresar.Name = "ingresar";
            this.ingresar.Size = new System.Drawing.Size(75, 23);
            this.ingresar.TabIndex = 0;
            this.ingresar.Text = "button1";
            this.ingresar.UseVisualStyleBackColor = true;
            this.ingresar.Click += new System.EventHandler(this.button1_Click);
            // 
            // textuser1
            // 
            this.textuser1.AccessibleName = "";
            this.textuser1.Location = new System.Drawing.Point(208, 145);
            this.textuser1.Name = "textuser1";
            this.textuser1.Size = new System.Drawing.Size(100, 22);
            this.textuser1.TabIndex = 1;
            // 
            // txtconclave
            // 
            this.txtconclave.AccessibleName = "";
            this.txtconclave.Location = new System.Drawing.Point(405, 145);
            this.txtconclave.Name = "txtconclave";
            this.txtconclave.Size = new System.Drawing.Size(100, 22);
            this.txtconclave.TabIndex = 2;
            this.txtconclave.TextChanged += new System.EventHandler(this.txtconclave_TextChanged);
            // 
            // UserControl1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.txtconclave);
            this.Controls.Add(this.textuser1);
            this.Controls.Add(this.ingresar);
            this.Name = "UserControl1";
            this.Size = new System.Drawing.Size(800, 450);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.Button ingresar;
        private System.Windows.Forms.TextBox textuser1;
        private System.Windows.Forms.TextBox txtconclave;
    }
}
