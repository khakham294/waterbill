namespace waterbill
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            label1 = new Label();
            inputCustomerName = new TextBox();
            label2 = new Label();
            comboCustomerType = new ComboBox();
            label3 = new Label();
            inputLastMonth = new TextBox();
            label4 = new Label();
            inputThisMonth = new TextBox();
            label5 = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            inputNumberOfPeople = new TextBox();
            button1 = new Button();
            label6 = new Label();
            label7 = new Label();
            inputWaterConsumption = new TextBox();
            label8 = new Label();
            contextMenuStrip2 = new ContextMenuStrip(components);
            inputBasePrice = new TextBox();
            label9 = new Label();
            inputEnvPhi = new TextBox();
            label10 = new Label();
            inputSubtotal = new TextBox();
            label11 = new Label();
            contextMenuStrip3 = new ContextMenuStrip(components);
            inputVATPhi = new TextBox();
            label12 = new Label();
            inputTotal = new TextBox();
            contextMenuStrip4 = new ContextMenuStrip(components);
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 21);
            label1.Name = "label1";
            label1.Size = new Size(103, 17);
            label1.TabIndex = 0;
            label1.Text = "Customer Name";
            // 
            // inputCustomerName
            // 
            inputCustomerName.Location = new Point(26, 41);
            inputCustomerName.Name = "inputCustomerName";
            inputCustomerName.Size = new Size(176, 25);
            inputCustomerName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(29, 98);
            label2.Name = "label2";
            label2.Size = new Size(95, 17);
            label2.TabIndex = 2;
            label2.Text = "Customer Type";
            label2.Click += label2_Click;
            // 
            // comboCustomerType
            // 
            comboCustomerType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboCustomerType.FormattingEnabled = true;
            comboCustomerType.Items.AddRange(new object[] { "Household customer", "Administrative agency, public services", "Production units", "Business services" });
            comboCustomerType.Location = new Point(29, 135);
            comboCustomerType.Name = "comboCustomerType";
            comboCustomerType.Size = new Size(173, 25);
            comboCustomerType.TabIndex = 3;
            comboCustomerType.SelectedIndexChanged += comboCustomerType_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(625, 21);
            label3.Name = "label3";
            label3.Size = new Size(159, 17);
            label3.TabIndex = 4;
            label3.Text = "Last month reading meter";
            // 
            // inputLastMonth
            // 
            inputLastMonth.Location = new Point(625, 41);
            inputLastMonth.Name = "inputLastMonth";
            inputLastMonth.Size = new Size(159, 25);
            inputLastMonth.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(625, 98);
            label4.Name = "label4";
            label4.Size = new Size(159, 17);
            label4.TabIndex = 6;
            label4.Text = "This month reading meter";
            // 
            // inputThisMonth
            // 
            inputThisMonth.Location = new Point(625, 135);
            inputThisMonth.Name = "inputThisMonth";
            inputThisMonth.Size = new Size(159, 25);
            inputThisMonth.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(29, 192);
            label5.Name = "label5";
            label5.Size = new Size(117, 17);
            label5.TabIndex = 8;
            label5.Text = "Number of people";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // inputNumberOfPeople
            // 
            inputNumberOfPeople.Location = new Point(29, 221);
            inputNumberOfPeople.Name = "inputNumberOfPeople";
            inputNumberOfPeople.Size = new Size(173, 25);
            inputNumberOfPeople.TabIndex = 10;
            inputNumberOfPeople.TextChanged += inputNumberOfPeople_TextChanged;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.Highlight;
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Location = new Point(625, 221);
            button1.Name = "button1";
            button1.Size = new Size(159, 33);
            button1.TabIndex = 11;
            button1.Text = "Calculate";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(29, 296);
            label6.Name = "label6";
            label6.Size = new Size(78, 32);
            label6.TabIndex = 12;
            label6.Text = "Result";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(26, 341);
            label7.Name = "label7";
            label7.Size = new Size(121, 17);
            label7.TabIndex = 13;
            label7.Text = "Water consumption";
            // 
            // inputWaterConsumption
            // 
            inputWaterConsumption.Enabled = false;
            inputWaterConsumption.Location = new Point(153, 338);
            inputWaterConsumption.Name = "inputWaterConsumption";
            inputWaterConsumption.Size = new Size(123, 25);
            inputWaterConsumption.TabIndex = 14;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(29, 378);
            label8.Name = "label8";
            label8.Size = new Size(83, 21);
            label8.TabIndex = 15;
            label8.Text = "Base Price:";
            // 
            // contextMenuStrip2
            // 
            contextMenuStrip2.Name = "contextMenuStrip2";
            contextMenuStrip2.Size = new Size(61, 4);
            // 
            // inputBasePrice
            // 
            inputBasePrice.Location = new Point(153, 374);
            inputBasePrice.Name = "inputBasePrice";
            inputBasePrice.Size = new Size(123, 25);
            inputBasePrice.TabIndex = 17;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(29, 409);
            label9.Name = "label9";
            label9.Size = new Size(49, 17);
            label9.TabIndex = 18;
            label9.Text = "Env Phi";
            // 
            // inputEnvPhi
            // 
            inputEnvPhi.Location = new Point(153, 409);
            inputEnvPhi.Name = "inputEnvPhi";
            inputEnvPhi.Size = new Size(123, 25);
            inputEnvPhi.TabIndex = 19;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(625, 338);
            label10.Name = "label10";
            label10.Size = new Size(56, 17);
            label10.TabIndex = 20;
            label10.Text = "Subtotal";
            // 
            // inputSubtotal
            // 
            inputSubtotal.Location = new Point(687, 338);
            inputSubtotal.Name = "inputSubtotal";
            inputSubtotal.Size = new Size(127, 25);
            inputSubtotal.TabIndex = 21;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(625, 374);
            label11.Name = "label11";
            label11.Size = new Size(50, 17);
            label11.TabIndex = 22;
            label11.Text = "VAT Phi";
            // 
            // contextMenuStrip3
            // 
            contextMenuStrip3.Name = "contextMenuStrip3";
            contextMenuStrip3.Size = new Size(61, 4);
            // 
            // inputVATPhi
            // 
            inputVATPhi.Location = new Point(687, 371);
            inputVATPhi.Name = "inputVATPhi";
            inputVATPhi.Size = new Size(127, 25);
            inputVATPhi.TabIndex = 24;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(557, 409);
            label12.Name = "label12";
            label12.Size = new Size(82, 37);
            label12.TabIndex = 25;
            label12.Text = "Total";
            // 
            // inputTotal
            // 
            inputTotal.Enabled = false;
            inputTotal.Location = new Point(687, 412);
            inputTotal.Name = "inputTotal";
            inputTotal.Size = new Size(127, 25);
            inputTotal.TabIndex = 26;
            // 
            // contextMenuStrip4
            // 
            contextMenuStrip4.Name = "contextMenuStrip4";
            contextMenuStrip4.Size = new Size(61, 4);
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(826, 449);
            Controls.Add(inputTotal);
            Controls.Add(label12);
            Controls.Add(inputVATPhi);
            Controls.Add(label11);
            Controls.Add(inputSubtotal);
            Controls.Add(label10);
            Controls.Add(inputEnvPhi);
            Controls.Add(label9);
            Controls.Add(inputBasePrice);
            Controls.Add(label8);
            Controls.Add(inputWaterConsumption);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(button1);
            Controls.Add(inputNumberOfPeople);
            Controls.Add(label5);
            Controls.Add(inputThisMonth);
            Controls.Add(label4);
            Controls.Add(inputLastMonth);
            Controls.Add(label3);
            Controls.Add(comboCustomerType);
            Controls.Add(label2);
            Controls.Add(inputCustomerName);
            Controls.Add(label1);
            Name = "Form1";
            Text = "WaterBill";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox inputCustomerName;
        private Label label2;
        private ComboBox comboCustomerType;
        private Label label3;
        private TextBox inputLastMonth;
        private Label label4;
        private TextBox inputThisMonth;
        private Label label5;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox inputNumberOfPeople;
        private Button button1;
        private Label label6;
        private Label label7;
        private TextBox inputWaterConsumption;
        private Label label8;
        private ContextMenuStrip contextMenuStrip2;
        private TextBox inputBasePrice;
        private Label label9;
        private TextBox inputEnvPhi;
        private Label label10;
        private TextBox inputSubtotal;
        private Label label11;
        private ContextMenuStrip contextMenuStrip3;
        private TextBox inputVATPhi;
        private Label label12;
        private TextBox inputTotal;
        private ContextMenuStrip contextMenuStrip4;
    }
}
