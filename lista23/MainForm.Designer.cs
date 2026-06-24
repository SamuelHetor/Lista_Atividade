/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 24/06/2026
 * Time: 10:24
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace lista23
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtMembroAtivo;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Label lblResultado;
		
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
			this.txtMembroAtivo = new System.Windows.Forms.TextBox();
			this.button1 = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(2, 94);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(209, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "Você não é um membro inativo? (sim/não):";
			// 
			// txtMembroAtivo
			// 
			this.txtMembroAtivo.Location = new System.Drawing.Point(217, 91);
			this.txtMembroAtivo.Name = "txtMembroAtivo";
			this.txtMembroAtivo.Size = new System.Drawing.Size(59, 20);
			this.txtMembroAtivo.TabIndex = 1;
			// 
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(197, 226);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(75, 23);
			this.button1.TabIndex = 2;
			this.button1.Text = "Verificar";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.Button1Click);
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(54, 146);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(198, 23);
			this.lblResultado.TabIndex = 3;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(284, 261);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.txtMembroAtivo);
			this.Controls.Add(this.label1);
			this.Name = "MainForm";
			this.Text = "lista23";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
