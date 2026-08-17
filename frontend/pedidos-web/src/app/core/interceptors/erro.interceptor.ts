import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';

import { NotificacaoService } from '../services/notificacao.service';

export const erroInterceptor: HttpInterceptorFn = (req, next) => {
  const notificacao = inject(NotificacaoService);

  return next(req).pipe(
    catchError((erro: HttpErrorResponse) => {
      notificacao.erro(extrairMensagem(erro));
      return throwError(() => erro);
    }),
  );
};

function extrairMensagem(erro: HttpErrorResponse): string {
  if (erro.status === 0) {
    return 'Não foi possível conectar à API. Verifique se o serviço está em execução.';
  }

  const corpo = erro.error;

  if (corpo?.errors) {
    const mensagens = Object.values(corpo.errors as Record<string, string[]>).flat();
    if (mensagens.length > 0) {
      return mensagens.join(' ');
    }
  }

  if (typeof corpo?.detail === 'string') {
    return corpo.detail;
  }

  if (typeof corpo?.title === 'string') {
    return corpo.title;
  }

  return 'Ocorreu um erro inesperado ao processar a requisição.';
}
