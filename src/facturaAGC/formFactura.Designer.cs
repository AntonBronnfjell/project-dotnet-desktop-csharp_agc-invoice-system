namespace facturaAGC
{
    partial class formFactura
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.textCantidad = new System.Windows.Forms.TextBox();
            this.textDescipcion = new System.Windows.Forms.TextBox();
            this.textPrecio = new System.Windows.Forms.TextBox();
            this.textSubtotal = new System.Windows.Forms.TextBox();
            this.textIVA = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioCredito = new System.Windows.Forms.RadioButton();
            this.radioDebito = new System.Windows.Forms.RadioButton();
            this.radioEfectivo = new System.Windows.Forms.RadioButton();
            this.buttonCalcular = new System.Windows.Forms.Button();
            this.buttonSalir = new System.Windows.Forms.Button();
            this.buttonLimpiar = new System.Windows.Forms.Button();
            this.textTotal = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(130, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Muebleria";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Cantidad";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 87);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Descripcion";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 113);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(37, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Precio";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(15, 139);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(46, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Subtotal";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 165);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(48, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "IVA (8.5)";
            // 
            // textCantidad
            // 
            this.textCantidad.Location = new System.Drawing.Point(66, 58);
            this.textCantidad.Name = "textCantidad";
            this.textCantidad.Size = new System.Drawing.Size(87, 20);
            this.textCantidad.TabIndex = 6;
            // 
            // textDescipcion
            // 
            this.textDescipcion.Location = new System.Drawing.Point(81, 84);
            this.textDescipcion.Name = "textDescipcion";
            this.textDescipcion.Size = new System.Drawing.Size(72, 20);
            this.textDescipcion.TabIndex = 7;
            // 
            // textPrecio
            // 
            this.textPrecio.Location = new System.Drawing.Point(53, 110);
            this.textPrecio.Name = "textPrecio";
            this.textPrecio.Size = new System.Drawing.Size(100, 20);
            this.textPrecio.TabIndex = 8;
            // 
            // textSubtotal
            // 
            this.textSubtotal.Location = new System.Drawing.Point(66, 136);
            this.textSubtotal.Name = "textSubtotal";
            this.textSubtotal.ReadOnly = true;
            this.textSubtotal.Size = new System.Drawing.Size(87, 20);
            this.textSubtotal.TabIndex = 9;
            // 
            // textIVA
            // 
            this.textIVA.Location = new System.Drawing.Point(66, 162);
            this.textIVA.Name = "textIVA";
            this.textIVA.ReadOnly = true;
            this.textIVA.Size = new System.Drawing.Size(87, 20);
            this.textIVA.TabIndex = 10;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioCredito);
            this.groupBox1.Controls.Add(this.radioDebito);
            this.groupBox1.Controls.Add(this.radioEfectivo);
            this.groupBox1.Location = new System.Drawing.Point(15, 214);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(285, 70);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Tipo de Pago";
            // 
            // radioCredito
            // 
            this.radioCredito.AutoSize = true;
            this.radioCredito.Location = new System.Drawing.Point(174, 34);
            this.radioCredito.Name = "radioCredito";
            this.radioCredito.Size = new System.Drawing.Size(86, 17);
            this.radioCredito.TabIndex = 2;
            this.radioCredito.TabStop = true;
            this.radioCredito.Text = "T. de Credito";
            this.radioCredito.UseVisualStyleBackColor = true;
            this.radioCredito.Click += new System.EventHandler(this.radioCredito_Click);
            // 
            // radioDebito
            // 
            this.radioDebito.AutoSize = true;
            this.radioDebito.Location = new System.Drawing.Point(84, 34);
            this.radioDebito.Name = "radioDebito";
            this.radioDebito.Size = new System.Drawing.Size(84, 17);
            this.radioDebito.TabIndex = 1;
            this.radioDebito.TabStop = true;
            this.radioDebito.Text = "T. de Debito";
            this.radioDebito.UseVisualStyleBackColor = true;
            this.radioDebito.Click += new System.EventHandler(this.radioDebito_Click);
            // 
            // radioEfectivo
            // 
            this.radioEfectivo.AutoSize = true;
            this.radioEfectivo.Location = new System.Drawing.Point(10, 34);
            this.radioEfectivo.Name = "radioEfectivo";
            this.radioEfectivo.Size = new System.Drawing.Size(64, 17);
            this.radioEfectivo.TabIndex = 0;
            this.radioEfectivo.TabStop = true;
            this.radioEfectivo.Text = "Efectivo";
            this.radioEfectivo.UseVisualStyleBackColor = true;
            this.radioEfectivo.Click += new System.EventHandler(this.radioEfectivo_Click);
            // 
            // buttonCalcular
            // 
            this.buttonCalcular.Location = new System.Drawing.Point(184, 58);
            this.buttonCalcular.Name = "buttonCalcular";
            this.buttonCalcular.Size = new System.Drawing.Size(116, 42);
            this.buttonCalcular.TabIndex = 12;
            this.buttonCalcular.Text = "Calcular";
            this.buttonCalcular.UseVisualStyleBackColor = true;
            this.buttonCalcular.Click += new System.EventHandler(this.buttonCalcular_Click);
            // 
            // buttonSalir
            // 
            this.buttonSalir.Location = new System.Drawing.Point(184, 186);
            this.buttonSalir.Name = "buttonSalir";
            this.buttonSalir.Size = new System.Drawing.Size(116, 23);
            this.buttonSalir.TabIndex = 13;
            this.buttonSalir.Text = "Salir";
            this.buttonSalir.UseVisualStyleBackColor = true;
            this.buttonSalir.Click += new System.EventHandler(this.buttonSalir_Click);
            // 
            // buttonLimpiar
            // 
            this.buttonLimpiar.Location = new System.Drawing.Point(184, 108);
            this.buttonLimpiar.Name = "buttonLimpiar";
            this.buttonLimpiar.Size = new System.Drawing.Size(116, 22);
            this.buttonLimpiar.TabIndex = 14;
            this.buttonLimpiar.Text = "Limpiar";
            this.buttonLimpiar.UseVisualStyleBackColor = true;
            this.buttonLimpiar.Click += new System.EventHandler(this.buttonLimpiar_Click);
            // 
            // textTotal
            // 
            this.textTotal.Location = new System.Drawing.Point(53, 188);
            this.textTotal.Name = "textTotal";
            this.textTotal.ReadOnly = true;
            this.textTotal.Size = new System.Drawing.Size(100, 20);
            this.textTotal.TabIndex = 15;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(13, 191);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(31, 13);
            this.label7.TabIndex = 16;
            this.label7.Text = "Total";
            // 
            // formFactura
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(320, 291);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.textTotal);
            this.Controls.Add(this.buttonLimpiar);
            this.Controls.Add(this.buttonSalir);
            this.Controls.Add(this.buttonCalcular);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.textIVA);
            this.Controls.Add(this.textSubtotal);
            this.Controls.Add(this.textPrecio);
            this.Controls.Add(this.textDescipcion);
            this.Controls.Add(this.textCantidad);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "formFactura";
            this.Text = "Factura AGC";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textCantidad;
        private System.Windows.Forms.TextBox textDescipcion;
        private System.Windows.Forms.TextBox textPrecio;
        private System.Windows.Forms.TextBox textSubtotal;
        private System.Windows.Forms.TextBox textIVA;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioCredito;
        private System.Windows.Forms.RadioButton radioDebito;
        private System.Windows.Forms.RadioButton radioEfectivo;
        private System.Windows.Forms.Button buttonCalcular;
        private System.Windows.Forms.Button buttonSalir;
        private System.Windows.Forms.Button buttonLimpiar;
        private System.Windows.Forms.TextBox textTotal;
        private System.Windows.Forms.Label label7;
    }
}

