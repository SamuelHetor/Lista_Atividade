/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 18/06/2026
 * Time: 08:19
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace lista_8
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Button btnverificar;
		private System.Windows.Forms.Label lbltitulo;
		private System.Windows.Forms.TextBox txtnumero1;
		private System.Windows.Forms.TextBox txtnumero2;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.TextBox txtnumero3;
		private System.Windows.Forms.Label lblresultado;
		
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
			this.lbltitulo = new System.Windows.Forms.Label();
			this.txtnumero1 = new System.Windows.Forms.TextBox();
			this.txtnumero2 = new System.Windows.Forms.TextBox();
			this.txtnumero3 = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.lblresultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// btnverificar
			// 
			this.btnverificar.Location = new System.Drawing.Point(136, 318);
			this.btnverificar.Name = "btnverificar";
			this.btnverificar.Size = new System.Drawing.Size(75, 23);
			this.btnverificar.TabIndex = 0;
			this.btnverificar.Text = "Verificar";
			this.btnverificar.UseVisualStyleBackColor = true;
			this.btnverificar.Click += new System.EventHandler(this.BtnverificarClick);
			// 
			// lbltitulo
			// 
			this.lbltitulo.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lbltitulo.Location = new System.Drawing.Point(54, 22);
			this.lbltitulo.Name = "lbltitulo";
			this.lbltitulo.Size = new System.Drawing.Size(258, 23);
			this.lbltitulo.TabIndex = 1;
			this.lbltitulo.Text = "Escreva 3 números diferentes:";
			// 
			// txtnumero1
			// 
			this.txtnumero1.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtnumero1.Location = new System.Drawing.Point(136, 92);
			this.txtnumero1.Name = "txtnumero1";
			this.txtnumero1.Size = new System.Drawing.Size(197, 26);
			this.txtnumero1.TabIndex = 2;
			// 
			// txtnumero2
			// 
			this.txtnumero2.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtnumero2.Location = new System.Drawing.Point(136, 136);
			this.txtnumero2.Name = "txtnumero2";
			this.txtnumero2.Size = new System.Drawing.Size(197, 26);
			this.txtnumero2.TabIndex = 3;
			// 
			// txtnumero3
			// 
			this.txtnumero3.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtnumero3.Location = new System.Drawing.Point(136, 185);
			this.txtnumero3.Name = "txtnumero3";
			this.txtnumero3.Size = new System.Drawing.Size(197, 26);
			this.txtnumero3.TabIndex = 4;
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(13, 92);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(117, 23);
			this.label1.TabIndex = 5;
			this.label1.Text = "Digite o 1° número:";
			// 
			// label2
			// 
			this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(12, 136);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(118, 23);
			this.label2.TabIndex = 6;
			this.label2.Text = "Digite o 2° número:";
			// 
			// label3
			// 
			this.label3.Font = new System.Drawing.Font("Microsoft YaHei", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.Location = new System.Drawing.Point(12, 185);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(118, 23);
			this.label3.TabIndex = 7;
			this.label3.Text = "Digite o 3° número:";
			// 
			// label4
			// 
			this.label4.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.Location = new System.Drawing.Point(13, 279);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(127, 23);
			this.label4.TabIndex = 8;
			this.label4.Text = "O maior número é o:";
			// 
			// lblresultado
			// 
			this.lblresultado.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblresultado.Location = new System.Drawing.Point(136, 276);
			this.lblresultado.Name = "lblresultado";
			this.lblresultado.Size = new System.Drawing.Size(100, 23);
			this.lblresultado.TabIndex = 9;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(363, 353);
			this.Controls.Add(this.lblresultado);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.txtnumero3);
			this.Controls.Add(this.txtnumero2);
			this.Controls.Add(this.txtnumero1);
			this.Controls.Add(this.lbltitulo);
			this.Controls.Add(this.btnverificar);
			this.Name = "MainForm";
			this.Text = "lista 8";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
