using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hospital_f
{
    internal class Program
    {
        static void Main()
        {
            
            Paciente[] pacienteF = new Paciente[100];

            int totalPacientes = 0;

          
            int opcao = 0;

          
            while (opcao != 4)
            {

                

                Console.WriteLine("╔════════════════════════════════════════════════╗");
                Console.WriteLine(" ║              MENU DE CADASTRO                ║");
                Console.WriteLine("╠════════════════════════════════════════════════╣");
                Console.WriteLine(" ║ 1 - Cadastrar Pacientes                      ║");
                Console.WriteLine(" ║ 2 - Pacientes na fila                        ║");
                Console.WriteLine(" ║ 3 - Deletar Cadastro                         ║");
                Console.WriteLine(" ║ 4 - Sair                                     ║");
                Console.WriteLine("╚════════════════════════════════════════════════╝");

                Console.Write("Escolha uma opção: ");
                int.TryParse(Console.ReadLine(), out opcao);

                switch (opcao)
                {
                    
                    case 1:
                        if (totalPacientes < 100)
                        {
                            Paciente p = new Paciente();
                            p.cadastrarP();

                           
                            pacienteF[totalPacientes] = p; 
                            totalPacientes++;             

                            Console.WriteLine("\n[Sucesso] Paciente adicionado à fila!");
                        }
                        else
                        {
                            Console.WriteLine("\n[Aviso] Fila cheia! Limite de 100 pacientes.");
                        }

                        break;

                    case 2:
                        if (totalPacientes == 0)
                        {
                            Console.WriteLine("Nenhum paciente na fila no momento.");
                        }
                        else
                        {
                            
                            for (int i = 0; i < totalPacientes; i++)
                            {
                                Console.WriteLine($"Posição {i + 1}º:");

                                pacienteF[i].mostrarCadastro();
                                Console.WriteLine("--------------------------------------------------");
                            }
                        }


                        break;
                    
                    case 3:

                if (totalPacientes == 0)
                {
                    Console.WriteLine("A fila já está vazia! Nenhum paciente esperando atendimento.");
                }
                else
                {
                    Console.WriteLine("Chamando paciente: {pacienteF[0].nome} para o atendimento!");
                    Console.WriteLine("Removendo da fila de espera...");


                    for (int i = 0; i < totalPacientes - 1; i++)
                    {
                        pacienteF[i] = pacienteF[i + 1];
                    }

                    pacienteF[totalPacientes - 1] = null;
                    totalPacientes--;


                }
                break;

                }
                
            }
            

                if (opcao != 4)
            {
                Console.WriteLine("\n╔════════════════════════════════════════════════╗");
                Console.WriteLine(" ║Pressione qualquer tecla para voltar ao menu..║");
                Console.WriteLine("╠════════════════════════════════════════════════╣");

                Console.WriteLine("");
                Console.ReadKey();
                Console.Clear();
            }

        }
    }
}
