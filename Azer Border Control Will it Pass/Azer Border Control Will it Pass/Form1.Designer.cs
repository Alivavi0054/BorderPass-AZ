namespace Azer_Border_Control_Will_it_Pass
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtItemName;
        private System.Windows.Forms.TextBox txtMaterial;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.NumericUpDown numValue;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.CheckBox chkBlockTransport;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label label5;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.txtMaterial = new System.Windows.Forms.TextBox();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.numValue = new System.Windows.Forms.NumericUpDown();
            this.btnCheck = new System.Windows.Forms.Button();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.chkBlockTransport = new System.Windows.Forms.CheckBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numValue)).BeginInit();
            this.SuspendLayout();
            // 
            // label1 - Item Name
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(40, 40);
            this.label1.Text = "Item Name:";
            // 
            // label2 - Material
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(40, 80);
            this.label2.Text = "Material:";
            // 
            // label3 - Quantity
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(40, 120);
            this.label3.Text = "Quantity:";
            // 
            // label4 - Value
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(40, 160);
            this.label4.Text = "Unit Value (₼):";
            // 
            // label5 - Description
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(40, 200);
            this.label5.Text = "Description:";
            // 
            // txtItemName
            // 
            this.txtItemName.Location = new System.Drawing.Point(160, 37);
            this.txtItemName.Size = new System.Drawing.Size(200, 20);
            // 
            // txtMaterial
            // 
            this.txtMaterial.Location = new System.Drawing.Point(160, 77);
            this.txtMaterial.Size = new System.Drawing.Size(200, 20);
            // 
            // numQuantity
            // 
            this.numQuantity.Location = new System.Drawing.Point(160, 117);
            this.numQuantity.Maximum = 1000;
            this.numQuantity.Value = 1;
            // 
            // numValue
            // 
            this.numValue.Location = new System.Drawing.Point(160, 157);
            this.numValue.Maximum = 10000;
            this.numValue.DecimalPlaces = 2;
            this.numValue.Value = 12.89M;
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(160, 197);
            this.txtDescription.Multiline = true;
            this.txtDescription.Size = new System.Drawing.Size(200, 60);
            // 
            // btnCheck
            // 
            this.btnCheck.Location = new System.Drawing.Point(160, 270);
            this.btnCheck.Size = new System.Drawing.Size(150, 40);
            this.btnCheck.Text = "Check Customs";
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // chkBlockTransport
            // 
            this.chkBlockTransport.AutoSize = true;
            this.chkBlockTransport.Checked = true;
            this.chkBlockTransport.Location = new System.Drawing.Point(160, 320);
            this.chkBlockTransport.Text = "Block transport if unsafe";
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(40, 360);
            this.txtResult.Multiline = true;
            this.txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResult.Size = new System.Drawing.Size(720, 200);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtItemName);
            this.Controls.Add(this.txtMaterial);
            this.Controls.Add(this.numQuantity);
            this.Controls.Add(this.numValue);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.btnCheck);
            this.Controls.Add(this.chkBlockTransport);
            this.Controls.Add(this.txtResult);
            this.Name = "Form1";
            this.Text = "Azer Border Control - Will It Pass?";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numValue)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion
    }
}
