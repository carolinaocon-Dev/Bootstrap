using static System.Collections.Specialized.BitVector32;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Numerics;
using System.Reflection.Emit;
using System.Reflection.Metadata.Ecma335;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Xml.Linq;

using System;

< html lang = "pt-BR" >
< head >
  < meta charset = "UTF-8" >
  < meta name = "viewport" content = "width=device-width, initial-scale=1.0" >
  < title > Café DevGrind </ title >
  < !--Bootstrap CSS-- >
  < link href = "https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel = "stylesheet" >
</ head >
< body >

< !--Navbar-- >
< nav class= "navbar navbar-expand-lg navbar-dark bg-dark sticky-top" >
  < div class= "container" >
    < a class= "navbar-brand" href = "#" >☕ DevGrind </ a >
    < button class= "navbar-toggler" type = "button" data - bs - toggle = "collapse" data - bs - target = "#navbarNav" aria - controls = "navbarNav" aria - expanded = "false" aria - label = "Toggle navigation" >
      < span class= "navbar-toggler-icon" ></ span >
    </ button >
    < div class= "collapse navbar-collapse" id = "navbarNav" >
      < ul class= "navbar-nav ms-auto" >
        < li class= "nav-item" >< a class= "nav-link active" href = "#" > Início </ a ></ li >
        < li class= "nav-item" >< a class= "nav-link" href = "#diferenciais" > Diferenciais </ a ></ li >
        < li class= "nav-item" >< a class= "nav-link" href = "#planos" > Planos </ a ></ li >
        < li class= "nav-item" >< a class= "nav-link" href = "#contato" > Contato </ a ></ li >
      </ ul >
    </ div >
  </ div >
</ nav >

< !--Hero Section-- >
< section class= "py-5" >
  < div class= "container" >
    < div class= "row align-items-center" >
      < div class= "col-12 col-md-7 text-center text-md-start mb-4 mb-md-0" >
        < h1 class= "display-4" > Bem - vindo ao Café DevGrind</h1>
        <p class= "lead" > O café perfeito para desenvolvedores que buscam energia e sabor para codar sem parar.</p>
        <a href="#planos" class= "btn btn-primary btn-lg" > Assine Agora </ a >
      </ div >
      < div class= "col-12 col-md-5 text-center" >
        < img src = "https://via.placeholder.com/300x300.png?text=Café+DevGrind" alt = "Café DevGrind" class= "img-fluid" >
      </ div >
    </ div >
  </ div >
</ section >

< !--Diferenciais Section-- >
< section id = "diferenciais" class= "bg-light py-5" >
  < div class= "container" >
    < h2 class= "text-center mb-5" > Nossos Diferenciais </ h2 >
    < div class= "row text-center" >
      < div class= "col-12 col-md-4 mb-4 mb-md-0" >
        < h5 > Grãos Selecionados </ h5 >
        < p > Somente os melhores grãos são escolhidos para garantir qualidade e sabor incomparáveis.</p>
      </div>
      <div class= "col-12 col-md-4 mb-4 mb-md-0" >
        < h5 > Torragem Artesanal </ h5 >
        < p > Cada lote é torrado com cuidado para realçar aroma e sabor únicos.</p>
      </div>
      <div class= "col-12 col-md-4" >
        < h5 > Entrega Rápida </ h5 >
        < p > Receba seu café fresco diretamente na sua casa, sem complicações.</p>
      </div>
    </div>
  </div>
</section>

<!-- Planos Section -->
<section id="planos" class= "py-5" >
  < div class= "container" >
    < h2 class= "text-center mb-5" > Nossos Planos </ h2 >
    < div class= "row" >
      < div class= "col-12 col-md-4 mb-4" >
        < div class= "card h-100" >
          < div class= "card-header text-center" > Plano Básico </ div >
          < div class= "card-body text-center" >
            < h5 class= "card-title" > R$29,90 / mês </ h5 >
            < p class= "card-text" > 1 pacote de 250g de café premium.</p>
            <a href="#contato" class= "btn btn-primary" > Assinar </ a >
          </ div >
        </ div >
      </ div >
      < div class= "col-12 col-md-4 mb-4" >
        < div class= "card h-100" >
          < div class= "card-header text-center" > Plano Padrão </ div >
          < div class= "card-body text-center" >
            < h5 class= "card-title" > R$49,90 / mês </ h5 >
            < p class= "card-text" > 2 pacotes de 250g + brindes exclusivos.</p>
            <a href="#contato" class= "btn btn-primary" > Assinar </ a >
          </ div >
        </ div >
      </ div >
      < div class= "col-12 col-md-4 mb-4" >
        < div class= "card h-100" >
          < div class= "card-header text-center" > Plano Premium </ div >
          < div class= "card-body text-center" >
            < h5 class= "card-title" > R$79,90 / mês </ h5 >
            < p class= "card-text" > 4 pacotes de 250g + brindes e acesso a eventos especiais.</p>
            <a href="#contato" class= "btn btn-primary" > Assinar </ a >
          </ div >
        </ div >
      </ div >
    </ div >
  </ div >
</ section >

< !--Contato Section-- >
< section id = "contato" class= "py-5 bg-light" >
  < div class= "container text-center" >
    < h2 > Contato </ h2 >
    < p > Fale conosco e tire suas dúvidas ou faça sua assinatura.</p>
    <button type="button" class= "btn btn-primary" data - bs - toggle = "modal" data - bs - target = "#contatoModal" >
      Abrir Formulário
    </ button >
  </ div >
</ section >

< !--Modal-- >
< div class= "modal fade" id = "contatoModal" tabindex = "-1" aria - labelledby = "contatoModalLabel" aria - hidden = "true" >
  < div class= "modal-dialog" >
    < div class= "modal-content" >
      < div class= "modal-header" >
        < h5 class= "modal-title" id = "contatoModalLabel" > Formulário de Contato</h5>
        <button type = "button" class= "btn-close" data - bs - dismiss = "modal" aria - label = "Fechar" ></ button >
      </ div >
      < div class= "modal-body" >
        < form >
          < div class= "mb-3" >
            < label for= "nome" class= "form-label" > Nome </ label >
            < input type = "text" class= "form-control" id = "nome" required >
          </ div >
          < div class= "mb-3" >
            < label for= "email" class= "form-label" > E - mail </ label >
            < input type = "email" class= "form-control" id = "email" required >
          </ div >
          < div class= "mb-3" >
            < label for= "mensagem" class= "form-label" > Mensagem </ label >
            < textarea class= "form-control" id = "mensagem" rows = "3" required ></ textarea >
          </ div >
          < button type = "submit" class= "btn btn-primary" > Enviar </ button >
        </ form >
      </ div >
    </ div >
  </ div >
</ div >

< !--Footer-- >
< footer class= "bg-dark text-white text-center py-3" >
  &copy; 2025 Café DevGrind. Todos os direitos reservados.
</footer>

<!-- Bootstrap JS -->
<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>