/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 17/06/2026
 * Time: 08:22
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace lista_aula
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Button btnverificar;
		private System.Windows.Forms.TextBox txtnumero;
		private System.Windows.Forms.Label llbnumero;
		private System.Windows.Forms.Label lblresultado;
		private System.Windows.Forms.Label label1;
		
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
			this.btnverificar = new System.Windows.Forms.Button();
			this.txtnumero = new System.Windows.Forms.TextBox();
			this.llbnumero = new System.Windows.Forms.Label();
			this.lblresultado = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// btnverificar
			// 
			this.btnverificar.Location = new System.Drawing.Point(101, 214);
			this.btnverificar.Name = "btnverificar";
			this.btnverificar.Size = new System.Drawing.Size(75, 23);
			this.btnverificar.TabIndex = 0;
			this.btnverificar.Text = "Verificar";
			this.btnverificar.UseVisualStyleBackColor = true;
			this.btnverificar.Click += new System.EventHandler(this.BtnverificarClick);
			// 
			// txtnumero
			// 
			this.txtnumero.Location = new System.Drawing.Point(172, 70);
			this.txtnumero.Name = "txtnumero";
			this.txtnumero.Size = new System.Drawing.Size(100, 20);
			this.txtnumero.TabIndex = 1;
			// 
			// llbnumero
			// 
			this.llbnumero.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.llbnumero.Location = new System.Drawing.Point(5, 71);
			this.llbnumero.Name = "llbnumero";
			this.llbnumero.Size = new System.Drawing.Size(161, 23);
			this.llbnumero.TabIndex = 2;
			this.llbnumero.Text = "Digite um numero par:";
			// 
			// lblresultado
			// 
			this.lblresultado.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblresultado.Location = new System.Drawing.Point(118, 158);
			this.lblresultado.Name = "lblresultado";
			this.lblresultado.Size = new System.Drawing.Size(100, 22);
			this.lblresultado.TabIndex = 3;
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(12, 160);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(100, 23);
			this.label1.TabIndex = 4;
			this.label1.Text = "Seu resultado e:";
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(284, 261);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.lblresultado);
			this.Controls.Add(this.llbnumero);
			this.Controls.Add(this.txtnumero);
			this.Controls.Add(this.btnverificar);
			this.Name = "MainForm";
			this.Text = "lista aula";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
