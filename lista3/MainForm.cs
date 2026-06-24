/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 24/06/2026
 * Time: 10:40
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace lista3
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

        string situacao;

        if (media >= 7)
        {
            situacao = "APROVADO";
        }
        else if (media <= 5)
        {
            situacao = "REPROVADO";
        }
        else
        {
            situacao = "RECUPERAÇÃO";
        }

        lblResultado.Text = "Aluno: {nome}\n" +
                            "Média: {media:F2}\n" +
                            "Situação: {situacao}";
    }
    else
    {
        lblResultado.Text = "Digite notas válidas.";
    }
		}
		
	}
}
