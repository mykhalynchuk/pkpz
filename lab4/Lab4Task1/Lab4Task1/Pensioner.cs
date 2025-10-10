using System;
namespace PensionApp.Models;


public class Address
{
    public string PostalCode { get; set; }  
    public string Country { get; set; }     
    public string Region { get; set; }      
    public string District { get; set; }    
    public string City { get; set; }        
    public string Street { get; set; }      
    public string Building { get; set; }    
    public string Apartment { get; set; }   

    
    public override string ToString()
    {
        return $"{PostalCode}, {Country}, {Region}, {District}, {City}, {Street} {Building}, кв. {Apartment}";
    }
}


public class Pensioner
{
    public string LastName { get; set; }    
    public string FirstName { get; set; }   
    public string Patronymic { get; set; }  
    public string Gender { get; set; }      
    public string Nationality { get; set; } 
    public DateTime BirthDate { get; set; } 
    public string Phone { get; set; }      
    public Address HomeAddress { get; set; } 
}