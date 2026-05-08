namespace SaveImageGrab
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.startCapture = new System.Windows.Forms.Button();
            this.logMessage = new System.Windows.Forms.Label();
            this.imageName = new System.Windows.Forms.Label();
            this.productName = new System.Windows.Forms.Label();
            this.storeName = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(171, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "Store Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 130);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(204, 36);
            this.label2.TabIndex = 1;
            this.label2.Text = "Product Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 191);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(272, 36);
            this.label3.TabIndex = 2;
            this.label3.Text = "Saved Image Name";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 265);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(194, 36);
            this.label4.TabIndex = 3;
            this.label4.Text = "Log Message";
            // 
            // startCapture
            // 
            this.startCapture.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.startCapture.Location = new System.Drawing.Point(577, 317);
            this.startCapture.Name = "startCapture";
            this.startCapture.Size = new System.Drawing.Size(221, 46);
            this.startCapture.TabIndex = 4;
            this.startCapture.Text = "Start Capture";
            this.startCapture.UseVisualStyleBackColor = true;
            this.startCapture.Click += new System.EventHandler(this.startCapture_Click);
            // 
            // logMessage
            // 
            this.logMessage.AutoEllipsis = true;
            this.logMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logMessage.Location = new System.Drawing.Point(315, 265);
            this.logMessage.Name = "logMessage";
            this.logMessage.Size = new System.Drawing.Size(1016, 36);
            this.logMessage.TabIndex = 5;
            this.logMessage.Text = "***";
            // 
            // imageName
            // 
            this.imageName.AutoEllipsis = true;
            this.imageName.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.imageName.Location = new System.Drawing.Point(315, 191);
            this.imageName.Name = "imageName";
            this.imageName.Size = new System.Drawing.Size(1016, 36);
            this.imageName.TabIndex = 6;
            this.imageName.Text = "***";
            // 
            // productName
            // 
            this.productName.AutoEllipsis = true;
            this.productName.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.productName.Location = new System.Drawing.Point(315, 130);
            this.productName.Name = "productName";
            this.productName.Size = new System.Drawing.Size(1016, 36);
            this.productName.TabIndex = 7;
            this.productName.Text = "***";
            // 
            // storeName
            // 
            this.storeName.AutoEllipsis = true;
            this.storeName.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.storeName.Location = new System.Drawing.Point(315, 60);
            this.storeName.Name = "storeName";
            this.storeName.Size = new System.Drawing.Size(1016, 36);
            this.storeName.TabIndex = 8;
            this.storeName.Text = "***";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(232, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(827, 32);
            this.label5.TabIndex = 9;
            this.label5.Text = "Note: Chrome browser is required for image capture to work.";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1357, 387);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.storeName);
            this.Controls.Add(this.productName);
            this.Controls.Add(this.imageName);
            this.Controls.Add(this.logMessage);
            this.Controls.Add(this.startCapture);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Save Images From Grab";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button startCapture;
        private System.Windows.Forms.Label logMessage;
        private System.Windows.Forms.Label imageName;
        private System.Windows.Forms.Label productName;
        private System.Windows.Forms.Label storeName;
        private System.Windows.Forms.Label label5;
    }
}

