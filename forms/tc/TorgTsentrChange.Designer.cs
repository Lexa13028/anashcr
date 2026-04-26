namespace anashcr.forms.tc
{
    partial class TorgTsentrChange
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label amount_PLabel;
            System.Windows.Forms.Label coeff_costLabel;
            System.Windows.Forms.Label costLabel;
            System.Windows.Forms.Label floorLabel;
            System.Windows.Forms.Label imageLabel;
            System.Windows.Forms.Label nameLabel;
            System.Windows.Forms.Label statusLabel;
            System.Windows.Forms.Label townLabel;
            this.mallBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.amount_PTextBox = new System.Windows.Forms.TextBox();
            this.coeff_costTextBox = new System.Windows.Forms.TextBox();
            this.costTextBox = new System.Windows.Forms.TextBox();
            this.floorTextBox = new System.Windows.Forms.TextBox();
            this.imageTextBox = new System.Windows.Forms.TextBox();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.statusTextBox = new System.Windows.Forms.TextBox();
            this.townTextBox = new System.Windows.Forms.TextBox();
            this.buttonback = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            amount_PLabel = new System.Windows.Forms.Label();
            coeff_costLabel = new System.Windows.Forms.Label();
            costLabel = new System.Windows.Forms.Label();
            floorLabel = new System.Windows.Forms.Label();
            imageLabel = new System.Windows.Forms.Label();
            nameLabel = new System.Windows.Forms.Label();
            statusLabel = new System.Windows.Forms.Label();
            townLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.mallBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // amount_PLabel
            // 
            amount_PLabel.AutoSize = true;
            amount_PLabel.Location = new System.Drawing.Point(220, 113);
            amount_PLabel.Name = "amount_PLabel";
            amount_PLabel.Size = new System.Drawing.Size(56, 13);
            amount_PLabel.TabIndex = 1;
            amount_PLabel.Text = "Amount P:";
            // 
            // coeff_costLabel
            // 
            coeff_costLabel.AutoSize = true;
            coeff_costLabel.Location = new System.Drawing.Point(220, 139);
            coeff_costLabel.Name = "coeff_costLabel";
            coeff_costLabel.Size = new System.Drawing.Size(58, 13);
            coeff_costLabel.TabIndex = 3;
            coeff_costLabel.Text = "Coeff cost:";
            // 
            // costLabel
            // 
            costLabel.AutoSize = true;
            costLabel.Location = new System.Drawing.Point(220, 165);
            costLabel.Name = "costLabel";
            costLabel.Size = new System.Drawing.Size(31, 13);
            costLabel.TabIndex = 5;
            costLabel.Text = "Cost:";
            // 
            // floorLabel
            // 
            floorLabel.AutoSize = true;
            floorLabel.Location = new System.Drawing.Point(220, 191);
            floorLabel.Name = "floorLabel";
            floorLabel.Size = new System.Drawing.Size(33, 13);
            floorLabel.TabIndex = 7;
            floorLabel.Text = "Floor:";
            // 
            // imageLabel
            // 
            imageLabel.AutoSize = true;
            imageLabel.Location = new System.Drawing.Point(220, 229);
            imageLabel.Name = "imageLabel";
            imageLabel.Size = new System.Drawing.Size(39, 13);
            imageLabel.TabIndex = 11;
            imageLabel.Text = "Image:";
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new System.Drawing.Point(220, 255);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new System.Drawing.Size(38, 13);
            nameLabel.TabIndex = 13;
            nameLabel.Text = "Name:";
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = true;
            statusLabel.Location = new System.Drawing.Point(220, 281);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new System.Drawing.Size(40, 13);
            statusLabel.TabIndex = 15;
            statusLabel.Text = "Status:";
            // 
            // townLabel
            // 
            townLabel.AutoSize = true;
            townLabel.Location = new System.Drawing.Point(220, 307);
            townLabel.Name = "townLabel";
            townLabel.Size = new System.Drawing.Size(37, 13);
            townLabel.TabIndex = 17;
            townLabel.Text = "Town:";
            // 
            // mallBindingSource
            // 
            this.mallBindingSource.DataSource = typeof(anashcr.DB.Mall);
            // 
            // amount_PTextBox
            // 
            this.amount_PTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.mallBindingSource, "Amount_P", true));
            this.amount_PTextBox.Location = new System.Drawing.Point(284, 110);
            this.amount_PTextBox.Name = "amount_PTextBox";
            this.amount_PTextBox.Size = new System.Drawing.Size(402, 20);
            this.amount_PTextBox.TabIndex = 2;
            // 
            // coeff_costTextBox
            // 
            this.coeff_costTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.mallBindingSource, "Coeff_cost", true));
            this.coeff_costTextBox.Location = new System.Drawing.Point(284, 136);
            this.coeff_costTextBox.Name = "coeff_costTextBox";
            this.coeff_costTextBox.Size = new System.Drawing.Size(402, 20);
            this.coeff_costTextBox.TabIndex = 4;
            // 
            // costTextBox
            // 
            this.costTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.mallBindingSource, "Cost", true));
            this.costTextBox.Location = new System.Drawing.Point(284, 162);
            this.costTextBox.Name = "costTextBox";
            this.costTextBox.Size = new System.Drawing.Size(402, 20);
            this.costTextBox.TabIndex = 6;
            // 
            // floorTextBox
            // 
            this.floorTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.mallBindingSource, "Floor", true));
            this.floorTextBox.Location = new System.Drawing.Point(284, 188);
            this.floorTextBox.Name = "floorTextBox";
            this.floorTextBox.Size = new System.Drawing.Size(402, 20);
            this.floorTextBox.TabIndex = 8;
            // 
            // imageTextBox
            // 
            this.imageTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.mallBindingSource, "Image", true));
            this.imageTextBox.Location = new System.Drawing.Point(284, 226);
            this.imageTextBox.Name = "imageTextBox";
            this.imageTextBox.Size = new System.Drawing.Size(402, 20);
            this.imageTextBox.TabIndex = 12;
            // 
            // nameTextBox
            // 
            this.nameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.mallBindingSource, "Name", true));
            this.nameTextBox.Location = new System.Drawing.Point(284, 252);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new System.Drawing.Size(402, 20);
            this.nameTextBox.TabIndex = 14;
            // 
            // statusTextBox
            // 
            this.statusTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.mallBindingSource, "Status", true));
            this.statusTextBox.Location = new System.Drawing.Point(284, 278);
            this.statusTextBox.Name = "statusTextBox";
            this.statusTextBox.Size = new System.Drawing.Size(402, 20);
            this.statusTextBox.TabIndex = 16;
            // 
            // townTextBox
            // 
            this.townTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.mallBindingSource, "Town", true));
            this.townTextBox.Location = new System.Drawing.Point(284, 304);
            this.townTextBox.Name = "townTextBox";
            this.townTextBox.Size = new System.Drawing.Size(402, 20);
            this.townTextBox.TabIndex = 18;
            // 
            // buttonback
            // 
            this.buttonback.Location = new System.Drawing.Point(38, 57);
            this.buttonback.Name = "buttonback";
            this.buttonback.Size = new System.Drawing.Size(75, 23);
            this.buttonback.TabIndex = 19;
            this.buttonback.Text = "Назад";
            this.buttonback.UseVisualStyleBackColor = true;
            this.buttonback.Click += new System.EventHandler(this.buttonback_Click);
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(402, 382);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(75, 23);
            this.buttonSave.TabIndex = 20;
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // TorgTsentrChange
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonback);
            this.Controls.Add(amount_PLabel);
            this.Controls.Add(this.amount_PTextBox);
            this.Controls.Add(coeff_costLabel);
            this.Controls.Add(this.coeff_costTextBox);
            this.Controls.Add(costLabel);
            this.Controls.Add(this.costTextBox);
            this.Controls.Add(floorLabel);
            this.Controls.Add(this.floorTextBox);
            this.Controls.Add(imageLabel);
            this.Controls.Add(this.imageTextBox);
            this.Controls.Add(nameLabel);
            this.Controls.Add(this.nameTextBox);
            this.Controls.Add(statusLabel);
            this.Controls.Add(this.statusTextBox);
            this.Controls.Add(townLabel);
            this.Controls.Add(this.townTextBox);
            this.Name = "TorgTsentrChange";
            this.Text = "TorgTsentrChange";
            ((System.ComponentModel.ISupportInitialize)(this.mallBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion


        private System.Windows.Forms.BindingSource mallBindingSource;
        private System.Windows.Forms.TextBox amount_PTextBox;
        private System.Windows.Forms.TextBox coeff_costTextBox;
        private System.Windows.Forms.TextBox costTextBox;
        private System.Windows.Forms.TextBox floorTextBox;
        private System.Windows.Forms.TextBox imageTextBox;
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.TextBox statusTextBox;
        private System.Windows.Forms.TextBox townTextBox;
        private System.Windows.Forms.Button buttonback;
        private System.Windows.Forms.Button buttonSave;
    }
}