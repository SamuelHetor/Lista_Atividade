/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 24/06/2026
 * Time: 10:35
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace lista2
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		void Button1Click(object sender, EventArgs e)
		{
	string nome = txtNome.Text;

    double nota1, nota2, nota3;

    if (double.TryParse(txtNota1.Text, out nota1) &&
        double.TryParse(txtNota2.Text, out nota2) &&
        double.TryParse(txtNota3.Text, out nota3))
    {
        double media = (nota1 + nota2 + nota3) / 3;

        string status;

        if (media >= 7)
        {
            status = "APROVADO";
        }
        else
        {
            status = "REPROVADO";
        }

        lblResultado.Text = "Aluno: {nome}\nMédia: {media:F2}\nStatus: {status}";
    }
    else
    {
        lblResultado.Text = "Digite notas válidas.";
    }
		}
		
		
	}
}
