using System;

public class Veiculo
{
    public int Id { get; set; }                            
    public string Modelo { get; set; } = string.Empty;      
    public string Marca { get; set; } = string.Empty;
    public decimal Preco { get; set; }                     
    public bool Disponivel { get; set; }                    
    public DateTime DataCadastro { get; set; }              
}