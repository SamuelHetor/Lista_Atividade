/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 23/06/2026
 * Time: 08:57
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace lista12
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.TextBox txtidade;
		private System.Windows.Forms.TextBox txtcnh;
		private System.Windows.Forms.Label lblresultado;
		private System.Windows.Forms.Button button1;
		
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
			this.label3 = new System.Windows.Forms.Label();
			this.txtidade = new System.Windows.Forms.TextBox();
			this.txtcnh = new System.Windows.Forms.TextBox();
			this.lblresultado = new System.Windows.Forms.Label();
			this.button1 = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(0, 70);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(156, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "Digite a sua idade:";
			// 
			// label2
			// 
			this.label2.Font = new System.Drawing.Font("Microsoft YaHei UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(0, 123);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(213, 23);
			this.label2.TabIndex = 1;
			this.label2.Text = "Você tem CNH?(Sim/Não):";
			// 
			// label3
			// 
			this.label3.Location = new System.Drawing.Point(113, 9);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(115, 23);
			this.label3.TabIndex = 2;
			this.label3.Text = "Permissão para dirigir";
			// 
			// txtidade
			// 
			this.txtidade.Location = new System.Drawing.Point(162, 70);
			this.txtidade.Name = "txtidade";
			this.txtidade.Size = new System.Drawing.Size(100, 20);
			this.txtidade.TabIndex = 3;
			// 
			// txtcnh
			// 
			this.txtcnh.Location = new System.Drawing.Point(219, 123);
			this.txtcnh.Name = "txtcnh";
			this.txtcnh.Size = new System.Drawing.Size(100, 20);
			this.txtcnh.TabIndex = 4;
			// 
			// lblresultado
			// 
			this.lblresultado.Location = new System.Drawing.Point(86, 220);
			this.lblresultado.Name = "lblresultado";
			this.lblresultado.Size = new System.Drawing.Size(166, 23);
			this.lblresultado.TabIndex = 5;
			// 
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(250, 263);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(75, 23);
			this.button1.TabIndex = 6;
			this.button1.Text = "Verificar";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.Button1Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(337, 298);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.lblresultado);
			this.Controls.Add(this.txtcnh);
			this.Controls.Add(this.txtidade);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Name = "MainForm";
			this.Text = "lista13";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
