import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ClienteSoapService } from '../services/cliente-soap.service';

@Component({
  selector: 'app-clientes',
  imports: [CommonModule],
  templateUrl: './clientes.html',
  styleUrl: './clientes.css',
})
export class Clientes implements OnInit {
  clientesXml!: string;

  constructor(private clienteSoap: ClienteSoapService) {}

  ngOnInit(): void {
    this.clienteSoap.listarClientes().subscribe(resp => {
      this.clientesXml = resp;
      console.log(resp);
    });
  }

  parsearXML(xml: string) {
    const parser = new DOMParser();
    const xmlDoc = parser.parseFromString(xml, 'text/xml');
    const clientes = xmlDoc.getElementsByTagName('Cliente');
    
    let lista: any[] = [];
    
    for (let i = 0; i < clientes.length; i++) {
      lista.push({
        id: clientes[i].getElementsByTagName('Id')[0].textContent,
        nombres: clientes[i].getElementsByTagName('Nombres')[0].textContent
      });
    }
    
    return lista;
  }
}
