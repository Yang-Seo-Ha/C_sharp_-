namespace WindowsFormsApp3
{
    partial class Form4
    {
        private System.ComponentModel.IContainer components = null;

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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.이름 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.국어 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.수학 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.영어 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.과학 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.사회 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(27, 12);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(316, 41);
            this.textBox1.TabIndex = 0;
            this.textBox1.Text = "학생 n 명의 성적표를 만들어줍니다. 오른쪽에서 수를 선택하고 버튼 클릭";
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(433, 25);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(120, 28);
            this.numericUpDown1.TabIndex = 1;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.이름,
            this.국어,
            this.수학,
            this.영어,
            this.과학,
            this.사회});
            this.dataGridView1.Location = new System.Drawing.Point(12, 79);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 30;
            this.dataGridView1.Size = new System.Drawing.Size(762, 347);
            this.dataGridView1.TabIndex = 3;
            // 
            // 이름
            // 
            this.이름.HeaderText = "이름";
            this.이름.MaxInputLength = 32;
            this.이름.MinimumWidth = 8;
            this.이름.Name = "이름";
            this.이름.Width = 120;
            // 
            // 국어
            // 
            this.국어.HeaderText = "국어";
            this.국어.MinimumWidth = 8;
            this.국어.Name = "국어";
            this.국어.Width = 80;
            // 
            // 수학
            // 
            this.수학.HeaderText = "수학";
            this.수학.MinimumWidth = 8;
            this.수학.Name = "수학";
            this.수학.Width = 80;
            // 
            // 영어
            // 
            this.영어.HeaderText = "영어";
            this.영어.MinimumWidth = 8;
            this.영어.Name = "영어";
            this.영어.Width = 80;
            // 
            // 과학
            // 
            this.과학.HeaderText = "과학";
            this.과학.MinimumWidth = 8;
            this.과학.Name = "과학";
            this.과학.Width = 80;
            // 
            // 사회
            // 
            this.사회.HeaderText = "사회";
            this.사회.MinimumWidth = 8;
            this.사회.Name = "사회";
            this.사회.Width = 80;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(626, 25);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(148, 28);
            this.button1.TabIndex = 4;
            this.button1.Text = "성적 생성";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.textBox1);
            this.Name = "Form4";
            this.Text = "가짜 성적표 만들기";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn 이름;
        private System.Windows.Forms.DataGridViewTextBoxColumn 국어;
        private System.Windows.Forms.DataGridViewTextBoxColumn 수학;
        private System.Windows.Forms.DataGridViewTextBoxColumn 영어;
        private System.Windows.Forms.DataGridViewTextBoxColumn 과학;
        private System.Windows.Forms.DataGridViewTextBoxColumn 사회;
        private System.Windows.Forms.Button button1;
    }
}
