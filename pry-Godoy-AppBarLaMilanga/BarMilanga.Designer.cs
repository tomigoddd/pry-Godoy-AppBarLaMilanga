namespace pry_Godoy_AppBarLaMilanga
{
    partial class BarMilanga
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
            this.dgvVentas = new System.Windows.Forms.DataGridView();
            this.Columna1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grbMozo = new System.Windows.Forms.GroupBox();
            this.txtMozoTotal = new System.Windows.Forms.TextBox();
            this.txtMozoNombre = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.btnMozoDelDia = new System.Windows.Forms.Button();
            this.grpVentasdiarias = new System.Windows.Forms.GroupBox();
            this.btnValidar = new System.Windows.Forms.Button();
            this.grbTotales = new System.Windows.Forms.GroupBox();
            this.txtGranTotal = new System.Windows.Forms.TextBox();
            this.txtTotalPostres = new System.Windows.Forms.TextBox();
            this.txtTotalBebCon = new System.Windows.Forms.TextBox();
            this.txtTotalBebSin = new System.Windows.Forms.TextBox();
            this.txtTotalComidas = new System.Windows.Forms.TextBox();
            this.lblPostres = new System.Windows.Forms.Label();
            this.lblbebcon = new System.Windows.Forms.Label();
            this.lblBebsin = new System.Windows.Forms.Label();
            this.lblComidas = new System.Windows.Forms.Label();
            this.lblTotalgral = new System.Windows.Forms.Label();
            this.btnTotales = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).BeginInit();
            this.grbMozo.SuspendLayout();
            this.grpVentasdiarias.SuspendLayout();
            this.grbTotales.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvVentas
            // 
            this.dgvVentas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVentas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Columna1,
            this.Column2,
            this.Column3,
            this.Column4});
            this.dgvVentas.Location = new System.Drawing.Point(7, 19);
            this.dgvVentas.Name = "dgvVentas";
            this.dgvVentas.Size = new System.Drawing.Size(456, 86);
            this.dgvVentas.TabIndex = 0;
            // 
            // Columna1
            // 
            this.Columna1.HeaderText = "Comida";
            this.Columna1.Name = "Columna1";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Bebidas sin alcohol";
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Bebidas con alcohol";
            this.Column3.Name = "Column3";
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Postres";
            this.Column4.Name = "Column4";
            // 
            // grbMozo
            // 
            this.grbMozo.Controls.Add(this.txtMozoTotal);
            this.grbMozo.Controls.Add(this.txtMozoNombre);
            this.grbMozo.Controls.Add(this.label2);
            this.grbMozo.Controls.Add(this.lblNombre);
            this.grbMozo.Controls.Add(this.btnMozoDelDia);
            this.grbMozo.Location = new System.Drawing.Point(4, 151);
            this.grbMozo.Name = "grbMozo";
            this.grbMozo.Size = new System.Drawing.Size(485, 115);
            this.grbMozo.TabIndex = 1;
            this.grbMozo.TabStop = false;
            this.grbMozo.Text = "Mozo del día";
            // 
            // txtMozoTotal
            // 
            this.txtMozoTotal.Location = new System.Drawing.Point(121, 74);
            this.txtMozoTotal.Name = "txtMozoTotal";
            this.txtMozoTotal.Size = new System.Drawing.Size(343, 20);
            this.txtMozoTotal.TabIndex = 4;
            // 
            // txtMozoNombre
            // 
            this.txtMozoNombre.Location = new System.Drawing.Point(121, 51);
            this.txtMozoNombre.Name = "txtMozoNombre";
            this.txtMozoNombre.Size = new System.Drawing.Size(343, 20);
            this.txtMozoNombre.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(8, 74);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.TabIndex = 2;
            this.label2.Text = "Importe Total:";
            // 
            // lblNombre
            // 
            this.lblNombre.Location = new System.Drawing.Point(8, 54);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(107, 20);
            this.lblNombre.TabIndex = 1;
            this.lblNombre.Text = "Nombre:";
            // 
            // btnMozoDelDia
            // 
            this.btnMozoDelDia.Location = new System.Drawing.Point(8, 19);
            this.btnMozoDelDia.Name = "btnMozoDelDia";
            this.btnMozoDelDia.Size = new System.Drawing.Size(107, 23);
            this.btnMozoDelDia.TabIndex = 0;
            this.btnMozoDelDia.Text = "Mozo del día";
            this.btnMozoDelDia.UseVisualStyleBackColor = true;
            this.btnMozoDelDia.Click += new System.EventHandler(this.btnMozoDelDia_Click_1);
            // 
            // grpVentasdiarias
            // 
            this.grpVentasdiarias.Controls.Add(this.btnValidar);
            this.grpVentasdiarias.Controls.Add(this.dgvVentas);
            this.grpVentasdiarias.Location = new System.Drawing.Point(5, 5);
            this.grpVentasdiarias.Name = "grpVentasdiarias";
            this.grpVentasdiarias.Size = new System.Drawing.Size(483, 140);
            this.grpVentasdiarias.TabIndex = 2;
            this.grpVentasdiarias.TabStop = false;
            this.grpVentasdiarias.Text = "Ventas diarias de mozos";
            // 
            // btnValidar
            // 
            this.btnValidar.Location = new System.Drawing.Point(7, 111);
            this.btnValidar.Name = "btnValidar";
            this.btnValidar.Size = new System.Drawing.Size(107, 23);
            this.btnValidar.TabIndex = 1;
            this.btnValidar.Text = "Validar datos";
            this.btnValidar.UseVisualStyleBackColor = true;
            this.btnValidar.Click += new System.EventHandler(this.btnValidar_Click_1);
            // 
            // grbTotales
            // 
            this.grbTotales.Controls.Add(this.txtGranTotal);
            this.grbTotales.Controls.Add(this.txtTotalPostres);
            this.grbTotales.Controls.Add(this.txtTotalBebCon);
            this.grbTotales.Controls.Add(this.txtTotalBebSin);
            this.grbTotales.Controls.Add(this.txtTotalComidas);
            this.grbTotales.Controls.Add(this.lblPostres);
            this.grbTotales.Controls.Add(this.lblbebcon);
            this.grbTotales.Controls.Add(this.lblBebsin);
            this.grbTotales.Controls.Add(this.lblComidas);
            this.grbTotales.Controls.Add(this.lblTotalgral);
            this.grbTotales.Controls.Add(this.btnTotales);
            this.grbTotales.Location = new System.Drawing.Point(4, 272);
            this.grbTotales.Name = "grbTotales";
            this.grbTotales.Size = new System.Drawing.Size(485, 199);
            this.grbTotales.TabIndex = 3;
            this.grbTotales.TabStop = false;
            this.grbTotales.Text = "Ventas totales";
            // 
            // txtGranTotal
            // 
            this.txtGranTotal.Location = new System.Drawing.Point(121, 163);
            this.txtGranTotal.Name = "txtGranTotal";
            this.txtGranTotal.Size = new System.Drawing.Size(343, 20);
            this.txtGranTotal.TabIndex = 10;
            // 
            // txtTotalPostres
            // 
            this.txtTotalPostres.Location = new System.Drawing.Point(121, 136);
            this.txtTotalPostres.Name = "txtTotalPostres";
            this.txtTotalPostres.Size = new System.Drawing.Size(343, 20);
            this.txtTotalPostres.TabIndex = 9;
            // 
            // txtTotalBebCon
            // 
            this.txtTotalBebCon.Location = new System.Drawing.Point(121, 107);
            this.txtTotalBebCon.Name = "txtTotalBebCon";
            this.txtTotalBebCon.Size = new System.Drawing.Size(343, 20);
            this.txtTotalBebCon.TabIndex = 8;
            // 
            // txtTotalBebSin
            // 
            this.txtTotalBebSin.Location = new System.Drawing.Point(121, 79);
            this.txtTotalBebSin.Name = "txtTotalBebSin";
            this.txtTotalBebSin.Size = new System.Drawing.Size(343, 20);
            this.txtTotalBebSin.TabIndex = 7;
            // 
            // txtTotalComidas
            // 
            this.txtTotalComidas.Location = new System.Drawing.Point(121, 49);
            this.txtTotalComidas.Name = "txtTotalComidas";
            this.txtTotalComidas.Size = new System.Drawing.Size(343, 20);
            this.txtTotalComidas.TabIndex = 6;
            // 
            // lblPostres
            // 
            this.lblPostres.Location = new System.Drawing.Point(8, 139);
            this.lblPostres.Name = "lblPostres";
            this.lblPostres.Size = new System.Drawing.Size(100, 23);
            this.lblPostres.TabIndex = 5;
            this.lblPostres.Text = "Postres:";
            // 
            // lblbebcon
            // 
            this.lblbebcon.Location = new System.Drawing.Point(8, 110);
            this.lblbebcon.Name = "lblbebcon";
            this.lblbebcon.Size = new System.Drawing.Size(100, 23);
            this.lblbebcon.TabIndex = 4;
            this.lblbebcon.Text = "Beb. c/alcohol:";
            // 
            // lblBebsin
            // 
            this.lblBebsin.Location = new System.Drawing.Point(6, 82);
            this.lblBebsin.Name = "lblBebsin";
            this.lblBebsin.Size = new System.Drawing.Size(100, 23);
            this.lblBebsin.TabIndex = 3;
            this.lblBebsin.Text = "Beb. s/alcohol:";
            // 
            // lblComidas
            // 
            this.lblComidas.Location = new System.Drawing.Point(8, 52);
            this.lblComidas.Name = "lblComidas";
            this.lblComidas.Size = new System.Drawing.Size(100, 23);
            this.lblComidas.TabIndex = 2;
            this.lblComidas.Text = "Comidas";
            // 
            // lblTotalgral
            // 
            this.lblTotalgral.Location = new System.Drawing.Point(8, 167);
            this.lblTotalgral.Name = "lblTotalgral";
            this.lblTotalgral.Size = new System.Drawing.Size(100, 23);
            this.lblTotalgral.TabIndex = 1;
            this.lblTotalgral.Text = "Total general:";
            // 
            // btnTotales
            // 
            this.btnTotales.Location = new System.Drawing.Point(8, 19);
            this.btnTotales.Name = "btnTotales";
            this.btnTotales.Size = new System.Drawing.Size(107, 21);
            this.btnTotales.TabIndex = 0;
            this.btnTotales.Text = "Totales";
            this.btnTotales.UseVisualStyleBackColor = true;
            this.btnTotales.Click += new System.EventHandler(this.btnTotales_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(510, 483);
            this.Controls.Add(this.grbTotales);
            this.Controls.Add(this.grpVentasdiarias);
            this.Controls.Add(this.grbMozo);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).EndInit();
            this.grbMozo.ResumeLayout(false);
            this.grbMozo.PerformLayout();
            this.grpVentasdiarias.ResumeLayout(false);
            this.grbTotales.ResumeLayout(false);
            this.grbTotales.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvVentas;
        private System.Windows.Forms.DataGridViewTextBoxColumn Columna1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.GroupBox grbMozo;
        private System.Windows.Forms.GroupBox grpVentasdiarias;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Button btnMozoDelDia;
        private System.Windows.Forms.Button btnValidar;
        private System.Windows.Forms.TextBox txtMozoTotal;
        private System.Windows.Forms.TextBox txtMozoNombre;
        private System.Windows.Forms.GroupBox grbTotales;
        private System.Windows.Forms.Button btnTotales;
        private System.Windows.Forms.TextBox txtGranTotal;
        private System.Windows.Forms.TextBox txtTotalPostres;
        private System.Windows.Forms.TextBox txtTotalBebCon;
        private System.Windows.Forms.TextBox txtTotalBebSin;
        private System.Windows.Forms.TextBox txtTotalComidas;
        private System.Windows.Forms.Label lblPostres;
        private System.Windows.Forms.Label lblbebcon;
        private System.Windows.Forms.Label lblBebsin;
        private System.Windows.Forms.Label lblComidas;
        private System.Windows.Forms.Label lblTotalgral;
    }
}

