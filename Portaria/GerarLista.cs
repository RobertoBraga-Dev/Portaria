using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Objects;

namespace Portaria
{
    public  class GerarLista
    {

        public void GerarListaPorteiros(List<Pessoa> pessoas, DateTime inicio, DateTime final)
        {
            if (final > inicio && pessoas.Count > 0)
            {
                bool isIrma = pessoas.Where(o=> o.Sexo == "F").Any() ? true : false;
  
                #region Carrega grupos de portaria
                
                //retorna porteiro(a)s
                

                List<Pessoa> g1 = pessoas.Where(p => p.Cargo == Cargo.Porteiro.ToString() && p.Grupo == 1).ToList();
                List<Pessoa> g2 = pessoas.Where(p => p.Cargo == Cargo.Porteiro.ToString() && p.Grupo == 2).ToList();
                List<Pessoa> g3 = pessoas.Where(p => p.Cargo == Cargo.Porteiro.ToString() && p.Grupo == 3).ToList();
                List<Pessoa> g4 = pessoas.Where(p => p.Cargo == Cargo.Porteiro.ToString() && p.Grupo == 4).ToList();
                //List<Pessoa> g5 = pessoas.Where(p => p.Cargo == Cargo.Porteiro.ToString() && p.Grupo == 5).ToList();
                #endregion


                #region Cria lista de sequência dos atendimentos à portaria
                List<string> SequenciaPortaria = new List<string>();
                string separador = ", ";

                List<string> nomes1 = new List<string>();
                List<string> nomes2 = new List<string>();
                List<string> nomes3 = new List<string>();
                List<string> nomes4 = new List<string>();
                //List<string> nomes5 = new List<string>();

                g1.ForEach(x => nomes1.Add(x.Nome));
                g2.ForEach(x => nomes2.Add(x.Nome));
                g3.ForEach(x => nomes3.Add(x.Nome));
                g4.ForEach(x => nomes4.Add(x.Nome));
                //g5.ForEach(x => nomes5.Add(x.Nome));



                SequenciaPortaria.Add(nomes1.Aggregate((p1, p2) => p1 + separador + p2));
                SequenciaPortaria.Add(nomes2.Aggregate((p1, p2) => p1 + separador + p2));
                
                SequenciaPortaria.Add(nomes3.Aggregate((p1, p2) => p1 + separador + p2));
                SequenciaPortaria.Add(nomes4.Aggregate((p1, p2) => p1 + separador + p2));
                //SequenciaPortaria.Add(nomes5.Aggregate((p1, p2) => p1 + separador + p2));
                             
                //SequenciaPortaria.Add(nomes2.Aggregate((p1, p2) => p1 + separador + p2));
                //SequenciaPortaria.Add(nomes3.Aggregate((p1, p2) => p1 + separador + p2));
                //SequenciaPortaria.Add(nomes1.Aggregate((p1, p2) => p1 + separador + p2));
                //SequenciaPortaria.Add(nomes2.Aggregate((p1, p2) => p1 + separador + p2));

                //SequenciaPortaria.Add(nomes3.Aggregate((p1, p2) => p1 + separador + p2));
                //SequenciaPortaria.Add(nomes1.Aggregate((p1, p2) => p1 + separador + p2));
                //SequenciaPortaria.Add(nomes2.Aggregate((p1, p2) => p1 + separador + p2));
                //SequenciaPortaria.Add(nomes3.Aggregate((p1, p2) => p1 + separador + p2));

             //   int sec_MariaDasDores = 3;

                #endregion

                List<ItemLista> janeiro = new List<ItemLista>();
                List<ItemLista> fevereiro = new List<ItemLista>();
                List<ItemLista> marco = new List<ItemLista>();
                List<ItemLista> abril = new List<ItemLista>();
                List<ItemLista> maio = new List<ItemLista>();
                List<ItemLista> junho = new List<ItemLista>();
                List<ItemLista> julho = new List<ItemLista>();
                List<ItemLista> agosto = new List<ItemLista>();
                List<ItemLista> setembro = new List<ItemLista>();
                List<ItemLista> outubro = new List<ItemLista>();
                List<ItemLista> novembro = new List<ItemLista>();
                List<ItemLista> dezembro = new List<ItemLista>();

                //int seqIrma = 0;

                int seq = 0;
                while (final >= inicio)
                {
                    string separadorNumerico = " - ";
                    string strDia = inicio.Day.ToString("00") + separadorNumerico;

                    if (inicio.DayOfWeek == DayOfWeek.Wednesday || //Quarta-feira
                        inicio.DayOfWeek == DayOfWeek.Saturday || //Sábado
                        inicio.DayOfWeek == DayOfWeek.Sunday) //Domingo
                    {

                        switch (inicio.Month)
                        {
                            case 1:
                                //if (isIrma && (inicio.DayOfWeek == DayOfWeek.Wednesday) && seq == sec_MariaDasDores)
                                //{
                                //    janeiro.Add(new ItemLista { Item = strDia + "#" + SequenciaPortaria[seqIrma] });
                                //    seqIrma = seqIrma == 4 ? 0 : (seqIrma + 1 == sec_MariaDasDores ? seqIrma + 2 : seqIrma + 1);
                                //}
                                //else 
                                    janeiro.Add(new ItemLista { Item = strDia + SequenciaPortaria[seq] });
                                break;
                            case 2:
                                //if (isIrma && (inicio.DayOfWeek == DayOfWeek.Wednesday) && seq == sec_MariaDasDores)
                                //{
                                //    fevereiro.Add(new ItemLista { Item = strDia + "#" + SequenciaPortaria[seqIrma] });
                                //    seqIrma = seqIrma == 4 ? 0 : (seqIrma + 1 == sec_MariaDasDores ? seqIrma + 2 : seqIrma + 1);
                                //}
                                //else 
                                    fevereiro.Add(new ItemLista { Item = strDia + SequenciaPortaria[seq] });
                                break;
                            case 3:
                                //if (isIrma && (inicio.DayOfWeek == DayOfWeek.Wednesday) && seq == sec_MariaDasDores)
                                //{
                                //    marco.Add(new ItemLista { Item = strDia + "#" + SequenciaPortaria[seqIrma] });
                                //    seqIrma = seqIrma == 4 ? 0 : (seqIrma + 1 == sec_MariaDasDores ? seqIrma + 2 : seqIrma + 1);
                                //}
                                //else 
                                    marco.Add(new ItemLista { Item = strDia + SequenciaPortaria[seq] });
                                break;
                            case 4:
                                //if (isIrma && (inicio.DayOfWeek == DayOfWeek.Wednesday) && seq == sec_MariaDasDores)
                                //{
                                //    abril.Add(new ItemLista { Item = strDia + "#" + SequenciaPortaria[seqIrma] });
                                //    seqIrma = seqIrma == 4 ? 0 : (seqIrma + 1 == sec_MariaDasDores ? seqIrma + 2 : seqIrma + 1);
                                //}
                                //else 
                                    abril.Add(new ItemLista { Item = strDia + SequenciaPortaria[seq] });
                                break;
                            case 5:
                                //if (isIrma && (inicio.DayOfWeek == DayOfWeek.Wednesday) && seq == sec_MariaDasDores)
                                //{
                                //    maio.Add(new ItemLista { Item = strDia + "#" + SequenciaPortaria[seqIrma] });
                                //    seqIrma = seqIrma == 4 ? 0 : (seqIrma + 1 == sec_MariaDasDores ? seqIrma + 2 : seqIrma + 1);
                                //}
                                //else 
                                    maio.Add(new ItemLista { Item = strDia + SequenciaPortaria[seq] });
                                break;
                            case 6:
                                //if (isIrma && (inicio.DayOfWeek == DayOfWeek.Wednesday) && seq == sec_MariaDasDores)
                                //{
                                //    junho.Add(new ItemLista { Item = strDia + "#" + SequenciaPortaria[seqIrma] });
                                //    seqIrma = seqIrma == 4 ? 0 : (seqIrma + 1 == sec_MariaDasDores ? seqIrma + 2 : seqIrma + 1);
                                //}
                                //else 
                                    junho.Add(new ItemLista { Item = strDia + SequenciaPortaria[seq] });
                                break;
                            case 7:
                                //if (isIrma && (inicio.DayOfWeek == DayOfWeek.Wednesday) && seq == sec_MariaDasDores)
                                //{
                                //    julho.Add(new ItemLista { Item = strDia + "#" + SequenciaPortaria[seqIrma] });
                                //    seqIrma = seqIrma == 4 ? 0 : (seqIrma + 1 == sec_MariaDasDores ? seqIrma + 2 : seqIrma + 1);
                                //}
                                //else 
                                    julho.Add(new ItemLista { Item = strDia + SequenciaPortaria[seq] });
                                break;
                            case 8:
                                //if (isIrma && (inicio.DayOfWeek == DayOfWeek.Wednesday) && seq == sec_MariaDasDores)
                                //{
                                //    agosto.Add(new ItemLista { Item = strDia + "#" + SequenciaPortaria[seqIrma] });
                                //    seqIrma = seqIrma == 4 ? 0 : (seqIrma + 1 == sec_MariaDasDores ? seqIrma + 2 : seqIrma + 1);
                                //}
                                //else 
                                    agosto.Add(new ItemLista { Item = strDia + SequenciaPortaria[seq] });
                                break;
                            case 9:
                                //if (isIrma && (inicio.DayOfWeek == DayOfWeek.Wednesday) && seq == sec_MariaDasDores)
                                //{
                                //    setembro.Add(new ItemLista { Item = strDia + "#" + SequenciaPortaria[seqIrma] });
                                //    seqIrma = seqIrma == 4 ? 0 : (seqIrma + 1 == sec_MariaDasDores ? seqIrma + 2 : seqIrma + 1);
                                //}
                                //else 
                                    setembro.Add(new ItemLista { Item = strDia + SequenciaPortaria[seq] });
                                break;
                            case 10:
                                //if (isIrma && (inicio.DayOfWeek == DayOfWeek.Wednesday) && seq == sec_MariaDasDores)
                                //{
                                //    outubro.Add(new ItemLista { Item = strDia + "#" + SequenciaPortaria[seqIrma] });
                                //    seqIrma = seqIrma == 4 ? 0 : (seqIrma + 1 == sec_MariaDasDores ? seqIrma + 2 : seqIrma + 1);
                                //}
                                //else 
                                    outubro.Add(new ItemLista { Item = strDia + SequenciaPortaria[seq] });
                                break;
                            case 11:
                                //if (isIrma && (inicio.DayOfWeek == DayOfWeek.Wednesday) && seq == sec_MariaDasDores)
                                //{
                                //    novembro.Add(new ItemLista { Item = strDia + "#" + SequenciaPortaria[seqIrma] });
                                //    seqIrma = seqIrma == 4 ? 0 : (seqIrma + 1 == sec_MariaDasDores ? seqIrma + 2 : seqIrma + 1);
                                //}
                                //else 
                                    novembro.Add(new ItemLista { Item = strDia + SequenciaPortaria[seq] });
                                break;
                            case 12:
                                //if (isIrma && (inicio.DayOfWeek == DayOfWeek.Wednesday) && seq == sec_MariaDasDores)
                                //{
                                //    dezembro.Add(new ItemLista { Item = strDia + "#" + SequenciaPortaria[seqIrma] });
                                //    seqIrma = seqIrma == 4 ? 0 : (seqIrma + 1 == sec_MariaDasDores ? seqIrma + 2 : seqIrma + 1);
                                //}
                                //else 
                                    dezembro.Add(new ItemLista { Item = strDia + SequenciaPortaria[seq] });
                                break;
                        }

                        seq++;
                        if (seq == SequenciaPortaria.Count)
                            seq = 0;
                    }                    

                    inicio = inicio.AddDays(1);
                }

                using (frmListaPortaria formRelatorio = new frmListaPortaria())
                {
                    formRelatorio.janeiro = janeiro;
                    formRelatorio.fevereiro = fevereiro;
                    formRelatorio.marco = marco;
                    formRelatorio.abril = abril;
                    formRelatorio.maio = maio;
                    formRelatorio.junho = junho;
                    formRelatorio.julho = julho;
                    formRelatorio.agosto = agosto;
                    formRelatorio.setembro = setembro;
                    formRelatorio.outubro = outubro;
                    formRelatorio.novembro = novembro;
                    formRelatorio.dezembro = dezembro;

                    formRelatorio.pessoas = pessoas;

                    formRelatorio.ShowDialog();                    
                }

                

                
                
            } 
        }


        


    }
}
