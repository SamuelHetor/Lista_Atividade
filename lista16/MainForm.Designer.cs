/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 24/06/2026
 * Time: 08:49
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace lista16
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
		private System.Windows.Forms.TextBox txtAssistiu;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.TextBox txtAssinante;
		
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
			this.txtAssinante = new System.Windows.Forms.TextBox();
			this.txtAssistiu = new System.Windows.Forms.TextBox();
			this.button1 = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(0, 40);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(174, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "É assinante do serviço? (sim/não):";
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(0, 105);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(206, 23);
			this.label2.TabIndex = 1;
			this.label2.Text = "Já assistiu à série anterior? (sim/não):";
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(15, 187);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(257, 23);
			this.lblResultado.TabIndex = 2;
			// 
			// txtAssinante
			// 
			this.txtAssinante.Location = new System.Drawing.Point(169, 37);
			this.txtAssinante.Name = "txtAssinante";
			this.txtAssinante.Size = new System.Drawing.Size(100, 20);
			this.txtAssinante.TabIndex = 3;
			// 
			// txtAssistiu
			// 
			this.txtAssistiu.Location = new System.Drawing.Point(186, 102);
			this.txtAssistiu.Name = "txtAssistiu";
			this.txtAssistiu.Size = new System.Drawing.Size(100, 20);
			this.txtAssistiu.TabIndex = 4;
			// 
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(194, 226);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(75, 23);
			this.button1.TabIndex = 5;
			this.button1.Text = "Verificar";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.Button1Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(284, 261);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.txtAssistiu);
			this.Controls.Add(this.txtAssinante);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Name = "MainForm";
			this.Text = "lista16";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
