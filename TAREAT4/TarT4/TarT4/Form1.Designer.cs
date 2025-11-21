namespace TarT4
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
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtCantidad = new System.Windows.Forms.TextBox();
            this.lblCod = new System.Windows.Forms.Label();
            this.lblPro = new System.Windows.Forms.Label();
            this.lblCant = new System.Windows.Forms.Label();
            this.lblPre = new System.Windows.Forms.Label();
            this.btnInser = new System.Windows.Forms.Button();
            this.btnMod = new System.Windows.Forms.Button();
            this.btnEli = new System.Windows.Forms.Button();
            this.txtIngPro = new System.Windows.Forms.TextBox();
            this.txtCodigoBuscar = new System.Windows.Forms.Button();
            this.lblinPr = new System.Windows.Forms.Label();
            this.btnOrd = new System.Windows.Forms.Button();
            this.dgvpr = new System.Windows.Forms.DataGridView();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvpr)).BeginInit();
            this.SuspendLayout();
            // 
            // txtCodigo
            // 
            this.txtCodigo.Location = new System.Drawing.Point(82, 21);
            this.txtCodigo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(169, 20);
            this.txtCodigo.TabIndex = 0;
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(85, 58);
            this.txtNombre.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(396, 20);
            this.txtNombre.TabIndex = 1;
            // 
            // txtCantidad
            // 
            this.txtCantidad.Location = new System.Drawing.Point(82, 103);
            this.txtCantidad.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtCantidad.Name = "txtCantidad";
            this.txtCantidad.Size = new System.Drawing.Size(169, 20);
            this.txtCantidad.TabIndex = 2;
            // 
            // lblCod
            // 
            this.lblCod.AutoSize = true;
            this.lblCod.Location = new System.Drawing.Point(26, 21);
            this.lblCod.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCod.Name = "lblCod";
            this.lblCod.Size = new System.Drawing.Size(40, 13);
            this.lblCod.TabIndex = 4;
            this.lblCod.Text = "Codigo";
            // 
            // lblPro
            // 
            this.lblPro.AutoSize = true;
            this.lblPro.Location = new System.Drawing.Point(26, 63);
            this.lblPro.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPro.Name = "lblPro";
            this.lblPro.Size = new System.Drawing.Size(50, 13);
            this.lblPro.TabIndex = 5;
            this.lblPro.Text = "Producto";
            // 
            // lblCant
            // 
            this.lblCant.AutoSize = true;
            this.lblCant.Location = new System.Drawing.Point(26, 108);
            this.lblCant.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCant.Name = "lblCant";
            this.lblCant.Size = new System.Drawing.Size(49, 13);
            this.lblCant.TabIndex = 6;
            this.lblCant.Text = "Cantidad";
            // 
            // lblPre
            // 
            this.lblPre.AutoSize = true;
            this.lblPre.Location = new System.Drawing.Point(284, 103);
            this.lblPre.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPre.Name = "lblPre";
            this.lblPre.Size = new System.Drawing.Size(37, 13);
            this.lblPre.TabIndex = 7;
            this.lblPre.Text = "Precio";
            // 
            // btnInser
            // 
            this.btnInser.Location = new System.Drawing.Point(28, 149);
            this.btnInser.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnInser.Name = "btnInser";
            this.btnInser.Size = new System.Drawing.Size(56, 19);
            this.btnInser.TabIndex = 8;
            this.btnInser.Text = "Insertar";
            this.btnInser.UseVisualStyleBackColor = true;
            this.btnInser.Click += new System.EventHandler(this.btnInser_Click);
            // 
            // btnMod
            // 
            this.btnMod.Location = new System.Drawing.Point(89, 149);
            this.btnMod.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnMod.Name = "btnMod";
            this.btnMod.Size = new System.Drawing.Size(56, 19);
            this.btnMod.TabIndex = 9;
            this.btnMod.Text = "Modificar";
            this.btnMod.UseVisualStyleBackColor = true;
            this.btnMod.Click += new System.EventHandler(this.btnMod_Click);
            // 
            // btnEli
            // 
            this.btnEli.Location = new System.Drawing.Point(150, 149);
            this.btnEli.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnEli.Name = "btnEli";
            this.btnEli.Size = new System.Drawing.Size(56, 19);
            this.btnEli.TabIndex = 10;
            this.btnEli.Text = "Eliminar";
            this.btnEli.UseVisualStyleBackColor = true;
            this.btnEli.Click += new System.EventHandler(this.btnEli_Click);
            // 
            // txtIngPro
            // 
            this.txtIngPro.Location = new System.Drawing.Point(312, 147);
            this.txtIngPro.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtIngPro.Name = "txtIngPro";
            this.txtIngPro.Size = new System.Drawing.Size(204, 20);
            this.txtIngPro.TabIndex = 11;
            // 
            // txtCodigoBuscar
            // 
            this.txtCodigoBuscar.Location = new System.Drawing.Point(519, 146);
            this.txtCodigoBuscar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtCodigoBuscar.Name = "txtCodigoBuscar";
            this.txtCodigoBuscar.Size = new System.Drawing.Size(56, 19);
            this.txtCodigoBuscar.TabIndex = 12;
            this.txtCodigoBuscar.Text = "Buscar";
            this.txtCodigoBuscar.UseVisualStyleBackColor = true;
            this.txtCodigoBuscar.Click += new System.EventHandler(this.btnBus_Click);
            // 
            // lblinPr
            // 
            this.lblinPr.AutoSize = true;
            this.lblinPr.Location = new System.Drawing.Point(226, 152);
            this.lblinPr.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblinPr.Name = "lblinPr";
            this.lblinPr.Size = new System.Drawing.Size(88, 13);
            this.lblinPr.TabIndex = 13;
            this.lblinPr.Text = "Ingrese Producto";
            // 
            // btnOrd
            // 
            this.btnOrd.Location = new System.Drawing.Point(495, 102);
            this.btnOrd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnOrd.Name = "btnOrd";
            this.btnOrd.Size = new System.Drawing.Size(56, 19);
            this.btnOrd.TabIndex = 15;
            this.btnOrd.Text = "Ordenar";
            this.btnOrd.UseVisualStyleBackColor = true;
            this.btnOrd.Click += new System.EventHandler(this.btnOrd_Click);
            // 
            // dgvpr
            // 
            this.dgvpr.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvpr.Location = new System.Drawing.Point(28, 172);
            this.dgvpr.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvpr.Name = "dgvpr";
            this.dgvpr.RowHeadersWidth = 51;
            this.dgvpr.RowTemplate.Height = 24;
            this.dgvpr.Size = new System.Drawing.Size(547, 198);
            this.dgvpr.TabIndex = 18;
            this.dgvpr.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvpr_CellContentClick);
            // 
            // txtPrecio
            // 
            this.txtPrecio.Location = new System.Drawing.Point(322, 102);
            this.txtPrecio.Margin = new System.Windows.Forms.Padding(2);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(158, 20);
            this.txtPrecio.TabIndex = 19;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.txtPrecio);
            this.Controls.Add(this.dgvpr);
            this.Controls.Add(this.btnOrd);
            this.Controls.Add(this.lblinPr);
            this.Controls.Add(this.txtCodigoBuscar);
            this.Controls.Add(this.txtIngPro);
            this.Controls.Add(this.btnEli);
            this.Controls.Add(this.btnMod);
            this.Controls.Add(this.btnInser);
            this.Controls.Add(this.lblPre);
            this.Controls.Add(this.lblCant);
            this.Controls.Add(this.lblPro);
            this.Controls.Add(this.lblCod);
            this.Controls.Add(this.txtCantidad);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.txtCodigo);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvpr)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtCantidad;
        private System.Windows.Forms.Label lblCod;
        private System.Windows.Forms.Label lblPro;
        private System.Windows.Forms.Label lblCant;
        private System.Windows.Forms.Label lblPre;
        private System.Windows.Forms.Button btnInser;
        private System.Windows.Forms.Button btnMod;
        private System.Windows.Forms.Button btnEli;
        private System.Windows.Forms.TextBox txtIngPro;
        private System.Windows.Forms.Button txtCodigoBuscar;
        private System.Windows.Forms.Label lblinPr;
        private System.Windows.Forms.Button btnOrd;
        private System.Windows.Forms.DataGridView dgvpr;
        private System.Windows.Forms.TextBox txtPrecio;
    }
}

