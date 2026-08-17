import { CurrencyPipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';

import { Pedido } from '../../../core/models/pedido.model';

@Component({
  selector: 'app-pedido-detalhe-dialog',
  imports: [CurrencyPipe, MatDialogModule, MatButtonModule, MatChipsModule, MatIconModule, MatTableModule],
  templateUrl: './pedido-detalhe-dialog.html',
  styleUrl: './pedido-detalhe-dialog.scss',
})
export class PedidoDetalheDialog {
  protected readonly pedido = inject<Pedido>(MAT_DIALOG_DATA);
  protected readonly colunas = ['nomeProduto', 'valorUnitario', 'quantidade', 'subtotal'];
}
