/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 24/06/2026
 * Time: 08:37
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace lista14
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.TextBox txtDesejoCarro;
		private System.Windows.Forms.TextBox txtDinheiro;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.lblResultado = new System.Windows.Forms.Label();
			this.button1 = new System.Windows.Forms.Button();
			this.txtDesejoCarro = new System.Windows.Forms.TextBox();
			this.txtDinheiro = new System.Windows.Forms.TextBox();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(3, 56);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(216, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "Deseja comprar um carro novo? (sim/não):";
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(3, 135);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(186, 23);
			this.label2.TabIndex = 1;
			this.label2.Text = "Tem dinheiro suficiente? (sim/não):";
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(26, 236);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(276, 23);
			this.lblResultado.TabIndex = 2;
			// 
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(255, 262);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(70, 40);
			this.button1.TabIndex = 3;
			this.button1.Text = "Finalizar compra";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.Button1Click);
			// 
			// txtDesejoCarro
			// 
			this.txtDesejoCarro.Location = new System.Drawing.Point(225, 53);
			this.txtDesejoCarro.Name = "txtDesejoCarro";
			this.txtDesejoCarro.Size = new System.Drawing.Size(100, 20);
			this.txtDesejoCarro.TabIndex = 4;
			// 
			// txtDinheiro
			// 
			this.txtDinheiro.Location = new System.Drawing.Point(225, 132);
			this.txtDinheiro.Name = "txtDinheiro";
			this.txtDinheiro.Size = new System.Drawing.Size(100, 20);
			this.txtDinheiro.TabIndex = 5;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(337, 314);
			this.Controls.Add(this.txtDinheiro);
			this.Controls.Add(this.txtDesejoCarro);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Name = "MainForm";
			this.Text = "lista14";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
