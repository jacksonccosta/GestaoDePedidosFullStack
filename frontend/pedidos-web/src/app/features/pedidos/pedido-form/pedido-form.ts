import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import {
  AbstractControl,
  FormArray,
  FormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDividerModule } from '@angular/material/divider';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSelectModule } from '@angular/material/select';
import { toSignal } from '@angular/core/rxjs-interop';

import { Produto } from '../../../core/models/produto.model';
import { PedidoRequest } from '../../../core/models/pedido.model';
import { PedidoService } from '../../../core/services/pedido.service';
import { ProdutoService } from '../../../core/services/produto.service';
import { NotificacaoService } from '../../../core/services/notificacao.service';

@Component({
  selector: 'app-pedido-form',
  imports: [
    CurrencyPipe,
    RouterLink,
    ReactiveFormsModule,
    MatButtonModule,
    MatCardModule,
    MatCheckboxModule,
    MatDividerModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatProgressBarModule,
    MatSelectModule,
  ],
  templateUrl: './pedido-form.html',
  styleUrl: './pedido-form.scss',
})
export class PedidoForm implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly pedidoService = inject(PedidoService);
  private readonly produtoService = inject(ProdutoService);
  private readonly notificacao = inject(NotificacaoService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  protected readonly produtos = signal<Produto[]>([]);
  protected readonly carregando = signal(false);
  protected readonly salvando = signal(false);
  protected readonly pedidoId = signal<number | null>(null);
  protected readonly editando = computed(() => this.pedidoId() !== null);

  protected readonly form = this.fb.group({
    nomeCliente: ['', [Validators.required, Validators.maxLength(60)]],
    emailCliente: ['', [Validators.required, Validators.email, Validators.maxLength(60)]],
    pago: [false],
    itens: this.fb.array([] as ReturnType<PedidoForm['criarItem']>[], [minimoUmItem]),
  });

  private readonly valorFormulario = toSignal(this.form.valueChanges, {
    initialValue: this.form.value,
  });

  protected readonly totalEstimado = computed(() => {
    this.valorFormulario();
    return this.itens.controls.reduce((total, item) => {
      const produto = this.produtoPorId(item.get('idProduto')?.value);
      const quantidade = Number(item.get('quantidade')?.value) || 0;
      return total + (produto?.valor ?? 0) * quantidade;
    }, 0);
  });

  get itens(): FormArray {
    return this.form.get('itens') as FormArray;
  }

  ngOnInit(): void {
    this.carregarProdutos();

    const idParametro = this.route.snapshot.paramMap.get('id');
    if (idParametro) {
      this.pedidoId.set(Number(idParametro));
      this.carregarPedido(Number(idParametro));
    } else {
      this.adicionarItem();
    }
  }

  protected adicionarItem(): void {
    this.itens.push(this.criarItem());
  }

  protected removerItem(indice: number): void {
    this.itens.removeAt(indice);
  }

  protected subtotal(indice: number): number {
    const item = this.itens.at(indice);
    const produto = this.produtoPorId(item.get('idProduto')?.value);
    const quantidade = Number(item.get('quantidade')?.value) || 0;
    return (produto?.valor ?? 0) * quantidade;
  }

  protected produtoPorId(id: number | null | undefined): Produto | undefined {
    return this.produtos().find((produto) => produto.id === id);
  }

  protected salvar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.notificacao.erro('Verifique os campos destacados antes de salvar.');
      return;
    }

    const requisicao: PedidoRequest = {
      nomeCliente: this.form.value.nomeCliente!.trim(),
      emailCliente: this.form.value.emailCliente!.trim(),
      pago: this.form.value.pago ?? false,
      itens: this.itens.controls.map((item) => ({
        idProduto: item.get('idProduto')!.value,
        quantidade: Number(item.get('quantidade')!.value),
      })),
    };

    this.salvando.set(true);

    const id = this.pedidoId();
    const operacao = id
      ? this.pedidoService.atualizar(id, requisicao)
      : this.pedidoService.criar(requisicao);

    operacao.subscribe({
      next: () => {
        this.notificacao.sucesso(
          id ? 'Pedido atualizado com sucesso.' : 'Pedido criado com sucesso.',
        );
        this.router.navigate(['/pedidos']);
      },
      error: () => this.salvando.set(false),
    });
  }

  private criarItem(produtoId: number | null = null, quantidade = 1) {
    return this.fb.group({
      idProduto: [produtoId, Validators.required],
      quantidade: [quantidade, [Validators.required, Validators.min(1)]],
    });
  }

  private carregarProdutos(): void {
    this.produtoService.listar().subscribe((produtos) => this.produtos.set(produtos));
  }

  private carregarPedido(id: number): void {
    this.carregando.set(true);
    this.pedidoService.obterPorId(id).subscribe({
      next: (pedido) => {
        this.form.patchValue({
          nomeCliente: pedido.nomeCliente,
          emailCliente: pedido.emailCliente,
          pago: pedido.pago,
        });
        this.itens.clear();
        for (const item of pedido.itensPedido) {
          this.itens.push(this.criarItem(item.idProduto, item.quantidade));
        }
        this.carregando.set(false);
      },
      error: () => {
        this.carregando.set(false);
        this.router.navigate(['/pedidos']);
      },
    });
  }
}

function minimoUmItem(controle: AbstractControl): ValidationErrors | null {
  const array = controle as FormArray;
  return array.length > 0 ? null : { minimoUmItem: true };
}
