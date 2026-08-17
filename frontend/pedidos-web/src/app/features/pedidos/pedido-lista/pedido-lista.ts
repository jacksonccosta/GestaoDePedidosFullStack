import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { Router } from '@angular/router';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSelectModule } from '@angular/material/select';
import { MatTableModule } from '@angular/material/table';
import { MatTooltipModule } from '@angular/material/tooltip';
import { debounceTime, distinctUntilChanged } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { Pedido } from '../../../core/models/pedido.model';
import { PedidoService } from '../../../core/services/pedido.service';
import { NotificacaoService } from '../../../core/services/notificacao.service';
import { PedidoDetalheDialog } from '../pedido-detalhe-dialog/pedido-detalhe-dialog';
import {
  ConfirmacaoDialog,
  ConfirmacaoDialogData,
} from '../../../shared/confirmacao-dialog/confirmacao-dialog';

@Component({
  selector: 'app-pedido-lista',
  imports: [
    CurrencyPipe,
    ReactiveFormsModule,
    MatButtonModule,
    MatCardModule,
    MatChipsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatPaginatorModule,
    MatProgressBarModule,
    MatSelectModule,
    MatTableModule,
    MatTooltipModule,
  ],
  templateUrl: './pedido-lista.html',
  styleUrl: './pedido-lista.scss',
})
export class PedidoLista implements OnInit {
  private readonly pedidoService = inject(PedidoService);
  private readonly notificacao = inject(NotificacaoService);
  private readonly dialog = inject(MatDialog);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly colunas = ['id', 'cliente', 'situacao', 'valorTotal', 'acoes'];
  protected readonly tamanhosPagina = [5, 10, 25, 50];

  protected readonly pedidos = signal<Pedido[]>([]);
  protected readonly total = signal(0);
  protected readonly carregando = signal(false);

  protected pagina = 0;
  protected tamanhoPagina = 10;

  protected readonly filtros = this.fb.group({
    nomeCliente: [''],
    pago: [null as boolean | null],
  });

  ngOnInit(): void {
    this.filtros.valueChanges
      .pipe(debounceTime(400), distinctUntilChanged(), takeUntilDestroyed(this.destroyRef))
      .subscribe(() => {
        this.pagina = 0;
        this.carregar();
      });

    this.carregar();
  }

  protected carregar(): void {
    this.carregando.set(true);

    this.pedidoService
      .listar({
        nomeCliente: this.filtros.value.nomeCliente,
        pago: this.filtros.value.pago,
        pagina: this.pagina + 1,
        tamanhoPagina: this.tamanhoPagina,
      })
      .subscribe({
        next: (resultado) => {
          this.pedidos.set(resultado.itens);
          this.total.set(resultado.total);
          this.carregando.set(false);
        },
        error: () => this.carregando.set(false),
      });
  }

  protected aoMudarPagina(evento: PageEvent): void {
    this.pagina = evento.pageIndex;
    this.tamanhoPagina = evento.pageSize;
    this.carregar();
  }

  protected limparFiltros(): void {
    this.filtros.reset({ nomeCliente: '', pago: null });
  }

  protected novo(): void {
    this.router.navigate(['/pedidos/novo']);
  }

  protected editar(pedido: Pedido): void {
    this.router.navigate(['/pedidos', pedido.id, 'editar']);
  }

  protected verDetalhes(pedido: Pedido): void {
    this.dialog.open(PedidoDetalheDialog, { data: pedido, width: '640px' });
  }

  protected excluir(pedido: Pedido): void {
    const dados: ConfirmacaoDialogData = {
      titulo: 'Remover pedido',
      mensagem: `Deseja realmente remover o pedido #${pedido.id} de ${pedido.nomeCliente}?`,
      textoConfirmar: 'Remover',
    };

    this.dialog
      .open(ConfirmacaoDialog, { data: dados, width: '420px' })
      .afterClosed()
      .subscribe((confirmado) => {
        if (!confirmado) {
          return;
        }

        this.pedidoService.remover(pedido.id).subscribe(() => {
          this.notificacao.sucesso('Pedido removido com sucesso.');
          if (this.pedidos().length === 1 && this.pagina > 0) {
            this.pagina -= 1;
          }
          this.carregar();
        });
      });
  }
}
