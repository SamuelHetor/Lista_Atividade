/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 24/06/2026
 * Time: 08:43
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace lista15
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtDiploma;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox txtIdade;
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
			this.txtDiploma = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.txtIdade = new System.Windows.Forms.TextBox();
			this.button1 = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(1, 72);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(238, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "Possui diploma de ensino superior? (sim/não):";
			// 
			// txtDiploma
			// 
			this.txtDiploma.Location = new System.Drawing.Point(225, 69);
			this.txtDiploma.Name = "txtDiploma";
			this.txtDiploma.Size = new System.Drawing.Size(100, 20);
			this.txtDiploma.TabIndex = 1;
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(12, 119);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(100, 23);
			this.label2.TabIndex = 2;
			this.label2.Text = "Sua idade:";
			// 
			// txtIdade
			// 
			this.txtIdade.Location = new System.Drawing.Point(79, 116);
			this.txtIdade.Name = "txtIdade";
			this.txtIdade.Size = new System.Drawing.Size(100, 20);
			this.txtIdade.TabIndex = 3;
			// 
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(351, 295);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(75, 23);
			this.button1.TabIndex = 4;
			this.button1.Text = "Verificar";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.Button1Click);
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(79, 234);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(266, 23);
			this.lblResultado.TabIndex = 5;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(438, 330);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.txtIdade);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.txtDiploma);
			this.Controls.Add(this.label1);
			this.Name = "MainForm";
			this.Text = "lista15";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
