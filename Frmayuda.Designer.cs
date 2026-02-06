namespace ActividadFormulario
{
    partial class Frmayuda
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btcerrar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btcerrar
            // 
            this.btcerrar.Location = new System.Drawing.Point(352, 318);
            this.btcerrar.Name = "btcerrar";
            this.btcerrar.Size = new System.Drawing.Size(75, 23);
            this.btcerrar.TabIndex = 0;
            this.btcerrar.Text = "Cerrar";
            this.btcerrar.UseVisualStyleBackColor = true;
            this.btcerrar.Click += new System.EventHandler(this.btcerrar_Click);
            // 
            // Frmayuda
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btcerrar);
            this.Name = "Frmayuda";
            this.Text = "Frmayudacs";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btcerrar;
    }
}