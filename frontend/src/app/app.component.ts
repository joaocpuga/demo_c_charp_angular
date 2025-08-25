import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { PedidosService, Pedido } from './pedidos.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html'
})
export class AppComponent implements OnInit {
  form: FormGroup;
  displayedColumns: string[] = ['id', 'produto', 'quantidade', 'valor', 'status'];
  pedidos: Pedido[] = [];

  constructor(private fb: FormBuilder, private pedidosService: PedidosService) {
    this.form = this.fb.group({
      produto: [''],
      quantidade: [0],
      valor: [0]
    });
  }

  ngOnInit() {
    this.loadPedidos();
  }

  loadPedidos() {
    this.pedidosService.getPedidos().subscribe(data => this.pedidos = data);
  }

  addPedido() {
    this.pedidosService.addPedido(this.form.value).subscribe(() => {
      this.form.reset({ produto: '', quantidade: 0, valor: 0 });
      this.loadPedidos();
    });
  }
}
