/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 18/06/2026
 * Time: 11:45
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace lista_10
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtnumero;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label lblresultado;
		private System.Windows.Forms.Button btnverificar;
		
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
			this.txtnumero = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.lblresultado = new System.Windows.Forms.Label();
			this.btnverificar = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(116, 9);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(121, 29);
			this.label1.TabIndex = 0;
			this.label1.Text = "Categorias";
			// 
			// txtnumero
			// 
			this.txtnumero.Font = new System.Drawing.Font("Arial Narrow", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtnumero.Location = new System.Drawing.Point(141, 169);
			this.txtnumero.Name = "txtnumero";
			this.txtnumero.Size = new System.Drawing.Size(130, 20);
			this.txtnumero.TabIndex = 1;
			// 
			// label2
			// 
			this.label2.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(12, 166);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(123, 23);
			this.label2.TabIndex = 2;
			this.label2.Text = "Digite a sua idade:";
			// 
			// lblresultado
			// 
			this.lblresultado.Location = new System.Drawing.Point(137, 253);
			this.lblresultado.Name = "lblresultado";
			this.lblresultado.Size = new System.Drawing.Size(100, 23);
			this.lblresultado.TabIndex = 3;
			// 
			// btnverificar
			// 
			this.btnverificar.Location = new System.Drawing.Point(278, 293);
			this.btnverificar.Name = "btnverificar";
			this.btnverificar.Size = new System.Drawing.Size(75, 23);
			this.btnverificar.TabIndex = 4;
			this.btnverificar.Text = "Verificar";
			this.btnverificar.UseVisualStyleBackColor = true;
			this.btnverificar.Click += new System.EventHandler(this.BtnverificarClick);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(365, 339);
			this.Controls.Add(this.btnverificar);
			this.Controls.Add(this.lblresultado);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.txtnumero);
			this.Controls.Add(this.label1);
			this.Name = "MainForm";
			this.Text = "lista 10";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
