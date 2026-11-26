namespace IF_FOOD
{
    partial class w_Imp_Lista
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
            lb_Lista = new ListBox();
            btn_Fechar = new Button();
            SuspendLayout();
            // 
            // lb_Lista
            // 
            lb_Lista.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb_Lista.FormattingEnabled = true;
            lb_Lista.HorizontalScrollbar = true;
            lb_Lista.ItemHeight = 36;
            lb_Lista.Location = new Point(7, 13);
            lb_Lista.Margin = new Padding(3, 4, 3, 4);
            lb_Lista.Name = "lb_Lista";
            lb_Lista.ScrollAlwaysVisible = true;
            lb_Lista.Size = new Size(787, 436);
            lb_Lista.TabIndex = 0;
            lb_Lista.SelectedIndexChanged += lb_Lista_SelectedIndexChanged;
            // 
            // btn_Fechar
            // 
            btn_Fechar.Font = new Font("Arial Narrow", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Fechar.Location = new Point(318, 469);
            btn_Fechar.Margin = new Padding(3, 4, 3, 4);
            btn_Fechar.Name = "btn_Fechar";
            btn_Fechar.Size = new Size(158, 64);
            btn_Fechar.TabIndex = 9;
            btn_Fechar.Text = "Fechar";
            btn_Fechar.UseVisualStyleBackColor = true;
            btn_Fechar.Click += btn_Fechar_Click;
            // 
            // w_Imp_Lista
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 543);
            Controls.Add(btn_Fechar);
            Controls.Add(lb_Lista);
            Margin = new Padding(3, 4, 3, 4);
            Name = "w_Imp_Lista";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Lista de ";
            Load += Imp_Lista_Load;
            ResumeLayout(false);
        }

        #endregion

        private ListBox lb_Lista;
        private Button btn_Fechar;
    }
}