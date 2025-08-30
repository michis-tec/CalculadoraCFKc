namespace CalculaCFK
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
            this.BnCalcular = new System.Windows.Forms.Button();
            this.TbCelsius = new System.Windows.Forms.TextBox();
            this.LbCelsius = new System.Windows.Forms.Label();
            this.LbFahreheit = new System.Windows.Forms.Label();
            this.LbKelvin = new System.Windows.Forms.Label();
            this.TbFahrenheit = new System.Windows.Forms.TextBox();
            this.TbKelvin = new System.Windows.Forms.TextBox();
            this.BnLimpiar = new System.Windows.Forms.Button();
            this.LbTitulo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // BnCalcular
            // 
            this.BnCalcular.BackColor = System.Drawing.Color.HotPink;
            this.BnCalcular.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BnCalcular.Location = new System.Drawing.Point(420, 164);
            this.BnCalcular.Name = "BnCalcular";
            this.BnCalcular.Size = new System.Drawing.Size(91, 29);
            this.BnCalcular.TabIndex = 0;
            this.BnCalcular.Text = "Calcular";
            this.BnCalcular.UseVisualStyleBackColor = false;
            this.BnCalcular.Click += new System.EventHandler(this.BnCalcular_Click);
            // 
            // TbCelsius
            // 
            this.TbCelsius.Location = new System.Drawing.Point(163, 138);
            this.TbCelsius.Name = "TbCelsius";
            this.TbCelsius.Size = new System.Drawing.Size(196, 22);
            this.TbCelsius.TabIndex = 1;
            this.TbCelsius.TextChanged += new System.EventHandler(this.TbCelsius_TextChanged);
            // 
            // LbCelsius
            // 
            this.LbCelsius.AutoSize = true;
            this.LbCelsius.BackColor = System.Drawing.Color.LightGray;
            this.LbCelsius.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbCelsius.Location = new System.Drawing.Point(65, 138);
            this.LbCelsius.Name = "LbCelsius";
            this.LbCelsius.Size = new System.Drawing.Size(84, 25);
            this.LbCelsius.TabIndex = 2;
            this.LbCelsius.Text = "Celsius";
            this.LbCelsius.Click += new System.EventHandler(this.LbCelsius_Click);
            // 
            // LbFahreheit
            // 
            this.LbFahreheit.AutoSize = true;
            this.LbFahreheit.BackColor = System.Drawing.Color.LightGray;
            this.LbFahreheit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbFahreheit.Location = new System.Drawing.Point(46, 206);
            this.LbFahreheit.Name = "LbFahreheit";
            this.LbFahreheit.Size = new System.Drawing.Size(103, 25);
            this.LbFahreheit.TabIndex = 3;
            this.LbFahreheit.Text = "Fahreheit";
            // 
            // LbKelvin
            // 
            this.LbKelvin.AutoSize = true;
            this.LbKelvin.BackColor = System.Drawing.Color.LightGray;
            this.LbKelvin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbKelvin.Location = new System.Drawing.Point(77, 259);
            this.LbKelvin.Name = "LbKelvin";
            this.LbKelvin.Size = new System.Drawing.Size(72, 25);
            this.LbKelvin.TabIndex = 4;
            this.LbKelvin.Text = "Kelvin";
            this.LbKelvin.Click += new System.EventHandler(this.label1_Click);
            // 
            // TbFahrenheit
            // 
            this.TbFahrenheit.Location = new System.Drawing.Point(163, 209);
            this.TbFahrenheit.Name = "TbFahrenheit";
            this.TbFahrenheit.Size = new System.Drawing.Size(196, 22);
            this.TbFahrenheit.TabIndex = 5;
            this.TbFahrenheit.TextChanged += new System.EventHandler(this.TbFahrenheit_TextChanged);
            // 
            // TbKelvin
            // 
            this.TbKelvin.Location = new System.Drawing.Point(163, 263);
            this.TbKelvin.Name = "TbKelvin";
            this.TbKelvin.Size = new System.Drawing.Size(196, 22);
            this.TbKelvin.TabIndex = 6;
            this.TbKelvin.TextChanged += new System.EventHandler(this.TbKelvin_TextChanged);
            // 
            // BnLimpiar
            // 
            this.BnLimpiar.BackColor = System.Drawing.Color.LightGreen;
            this.BnLimpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BnLimpiar.Location = new System.Drawing.Point(420, 230);
            this.BnLimpiar.Name = "BnLimpiar";
            this.BnLimpiar.Size = new System.Drawing.Size(91, 28);
            this.BnLimpiar.TabIndex = 7;
            this.BnLimpiar.Text = "Limpiar";
            this.BnLimpiar.UseVisualStyleBackColor = false;
            this.BnLimpiar.Click += new System.EventHandler(this.BnLimpiar_Click);
            // 
            // LbTitulo
            // 
            this.LbTitulo.AutoSize = true;
            this.LbTitulo.BackColor = System.Drawing.Color.Transparent;
            this.LbTitulo.Font = new System.Drawing.Font("Britannic Bold", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbTitulo.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LbTitulo.Location = new System.Drawing.Point(155, 50);
            this.LbTitulo.Name = "LbTitulo";
            this.LbTitulo.Size = new System.Drawing.Size(296, 44);
            this.LbTitulo.TabIndex = 8;
            this.LbTitulo.Text = "TEMPERATURAS";
            this.LbTitulo.Click += new System.EventHandler(this.LbTitulo_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LemonChiffon;
            this.BackgroundImage = global::CalculaCFK.Properties.Resources.ciencia;
            this.ClientSize = new System.Drawing.Size(577, 404);
            this.Controls.Add(this.LbTitulo);
            this.Controls.Add(this.BnLimpiar);
            this.Controls.Add(this.TbKelvin);
            this.Controls.Add(this.TbFahrenheit);
            this.Controls.Add(this.LbKelvin);
            this.Controls.Add(this.LbFahreheit);
            this.Controls.Add(this.LbCelsius);
            this.Controls.Add(this.TbCelsius);
            this.Controls.Add(this.BnCalcular);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BnCalcular;
        private System.Windows.Forms.TextBox TbCelsius;
        private System.Windows.Forms.Label LbCelsius;
        private System.Windows.Forms.Label LbFahreheit;
        private System.Windows.Forms.Label LbKelvin;
        private System.Windows.Forms.TextBox TbFahrenheit;
        private System.Windows.Forms.TextBox TbKelvin;
        private System.Windows.Forms.Button BnLimpiar;
        private System.Windows.Forms.Label LbTitulo;
    }
}

