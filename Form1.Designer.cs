namespace _3O_LIDTS_RodrigoNandayapa_03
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
            this.BtnCalcularTemps = new System.Windows.Forms.Button();
            this.BtnLimpiar = new System.Windows.Forms.Button();
            this.TbCelcius = new System.Windows.Forms.TextBox();
            this.TbFahrenhait = new System.Windows.Forms.TextBox();
            this.TbKelvin = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // BtnCalcularTemps
            // 
            this.BtnCalcularTemps.BackColor = System.Drawing.Color.RosyBrown;
            this.BtnCalcularTemps.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCalcularTemps.Location = new System.Drawing.Point(87, 480);
            this.BtnCalcularTemps.Name = "BtnCalcularTemps";
            this.BtnCalcularTemps.Size = new System.Drawing.Size(109, 46);
            this.BtnCalcularTemps.TabIndex = 0;
            this.BtnCalcularTemps.Text = "Calcular";
            this.BtnCalcularTemps.UseVisualStyleBackColor = false;
            this.BtnCalcularTemps.Click += new System.EventHandler(this.btnCalcularTemps_Click);
            // 
            // BtnLimpiar
            // 
            this.BtnLimpiar.BackColor = System.Drawing.Color.RosyBrown;
            this.BtnLimpiar.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnLimpiar.Location = new System.Drawing.Point(268, 480);
            this.BtnLimpiar.Name = "BtnLimpiar";
            this.BtnLimpiar.Size = new System.Drawing.Size(109, 46);
            this.BtnLimpiar.TabIndex = 1;
            this.BtnLimpiar.Text = "Limpiar";
            this.BtnLimpiar.UseVisualStyleBackColor = false;
            this.BtnLimpiar.Click += new System.EventHandler(this.BtnLimpiar_Click);
            // 
            // TbCelcius
            // 
            this.TbCelcius.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TbCelcius.Location = new System.Drawing.Point(184, 200);
            this.TbCelcius.Name = "TbCelcius";
            this.TbCelcius.Size = new System.Drawing.Size(171, 28);
            this.TbCelcius.TabIndex = 2;
            // 
            // TbFahrenhait
            // 
            this.TbFahrenhait.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TbFahrenhait.Location = new System.Drawing.Point(184, 251);
            this.TbFahrenhait.Name = "TbFahrenhait";
            this.TbFahrenhait.Size = new System.Drawing.Size(171, 28);
            this.TbFahrenhait.TabIndex = 3;
            // 
            // TbKelvin
            // 
            this.TbKelvin.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TbKelvin.Location = new System.Drawing.Point(184, 302);
            this.TbKelvin.Name = "TbKelvin";
            this.TbKelvin.Size = new System.Drawing.Size(171, 28);
            this.TbKelvin.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(131, 109);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(246, 32);
            this.label1.TabIndex = 6;
            this.label1.Text = "TEMPERATURAS";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(88, 200);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 22);
            this.label2.TabIndex = 7;
            this.label2.Text = "Celcius:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(83, 257);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 22);
            this.label3.TabIndex = 8;
            this.label3.Text = "Fahrenhait:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(90, 305);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 22);
            this.label4.TabIndex = 9;
            this.label4.Text = "Kelvin:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::_3O_LIDTS_RodrigoNandayapa_03.Properties.Resources.Logo_de_la_UNACH_svg;
            this.pictureBox1.Location = new System.Drawing.Point(526, 49);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(184, 173);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightCyan;
            this.ClientSize = new System.Drawing.Size(722, 639);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TbKelvin);
            this.Controls.Add(this.TbFahrenhait);
            this.Controls.Add(this.TbCelcius);
            this.Controls.Add(this.BtnLimpiar);
            this.Controls.Add(this.BtnCalcularTemps);
            this.Name = "Form1";
            this.Text = "Actividad 03. Convertidor de Temperatura";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtnCalcularTemps;
        private System.Windows.Forms.Button BtnLimpiar;
        private System.Windows.Forms.TextBox TbCelcius;
        private System.Windows.Forms.TextBox TbFahrenhait;
        private System.Windows.Forms.TextBox TbKelvin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

