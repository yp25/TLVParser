namespace TLVParser
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.tbTLVHexInput = new System.Windows.Forms.TextBox();
            this.label113 = new System.Windows.Forms.Label();
            this.btnParseTLV = new System.Windows.Forms.Button();
            this.treeView = new System.Windows.Forms.TreeView();
            this.btnCopy = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.rtbLog = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // tbTLVHexInput
            // 
            this.tbTLVHexInput.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbTLVHexInput.Location = new System.Drawing.Point(82, 6);
            this.tbTLVHexInput.Name = "tbTLVHexInput";
            this.tbTLVHexInput.Size = new System.Drawing.Size(998, 20);
            this.tbTLVHexInput.TabIndex = 144;
            this.tbTLVHexInput.Text = resources.GetString("tbTLVHexInput.Text");
            // 
            // label113
            // 
            this.label113.AutoSize = true;
            this.label113.Location = new System.Drawing.Point(12, 9);
            this.label113.Name = "label113";
            this.label113.Size = new System.Drawing.Size(54, 13);
            this.label113.TabIndex = 143;
            this.label113.Text = "TLV Input";
            // 
            // btnParseTLV
            // 
            this.btnParseTLV.Location = new System.Drawing.Point(82, 32);
            this.btnParseTLV.Name = "btnParseTLV";
            this.btnParseTLV.Size = new System.Drawing.Size(75, 23);
            this.btnParseTLV.TabIndex = 142;
            this.btnParseTLV.Text = "Parse";
            this.btnParseTLV.UseVisualStyleBackColor = true;
            this.btnParseTLV.Click += new System.EventHandler(this.btnParseTLV_Click);
            // 
            // treeView
            // 
            this.treeView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.treeView.Location = new System.Drawing.Point(12, 70);
            this.treeView.Name = "treeView";
            this.treeView.Size = new System.Drawing.Size(1068, 428);
            this.treeView.TabIndex = 141;
            // 
            // btnCopy
            // 
            this.btnCopy.Location = new System.Drawing.Point(163, 32);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(156, 23);
            this.btnCopy.TabIndex = 145;
            this.btnCopy.Text = "Copy result to clipboard";
            this.btnCopy.UseVisualStyleBackColor = true;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(325, 32);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(156, 23);
            this.btnClear.TabIndex = 146;
            this.btnClear.Text = "Clear Tree Node";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // rtbLog
            // 
            this.rtbLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbLog.Location = new System.Drawing.Point(12, 504);
            this.rtbLog.Name = "rtbLog";
            this.rtbLog.Size = new System.Drawing.Size(1068, 428);
            this.rtbLog.TabIndex = 147;
            this.rtbLog.Text = "";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1092, 945);
            this.Controls.Add(this.rtbLog);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnCopy);
            this.Controls.Add(this.tbTLVHexInput);
            this.Controls.Add(this.label113);
            this.Controls.Add(this.btnParseTLV);
            this.Controls.Add(this.treeView);
            this.Name = "Form1";
            this.Text = "TLV Parser";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbTLVHexInput;
        private System.Windows.Forms.Label label113;
        private System.Windows.Forms.Button btnParseTLV;
        private System.Windows.Forms.TreeView treeView;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.RichTextBox rtbLog;
    }
}

