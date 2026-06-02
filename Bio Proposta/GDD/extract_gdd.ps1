$word = New-Object -ComObject Word.Application
$word.Visible = $false
$doc = $word.Documents.Open("C:\Users\suporte\Projeto Unity\Bio Proposta\GDD\Documento de Design de Jogo (GDD) 0.3.9.docx")
$doc.Content.Text | Out-File -Encoding utf8 "C:\Users\suporte\Projeto Unity\Bio Proposta\GDD\GDD_texto.txt"
$doc.Close()
$word.Quit()
