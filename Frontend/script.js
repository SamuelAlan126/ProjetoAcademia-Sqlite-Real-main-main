const API_URL = "http://localhost:5188/api";
let alunoLogadoId = null;
let dadosAlunoAtual = null; // Armazena dados completos do aluno

// --- Lógica de Autenticação ---

function toggleAuth(mode) {
    document.querySelectorAll('.auth-tabs button').forEach(b => b.classList.remove('active'));
    document.getElementById('auth-msg').innerText = '';

    if (mode === 'login') {
        document.getElementById('login-form').classList.remove('hidden');
        document.getElementById('cadastro-form').classList.add('hidden');
        document.querySelectorAll('.auth-tabs button')[0].classList.add('active');
    } else {
        document.getElementById('login-form').classList.add('hidden');
        document.getElementById('cadastro-form').classList.remove('hidden');
        document.querySelectorAll('.auth-tabs button')[1].classList.add('active');
        garantirPlanosExistem();
    }
}

function selecionarPlanoOption(element, nome, valor) {
    document.querySelectorAll('.plan-option').forEach(el => el.classList.remove('selected'));
    element.classList.add('selected');
    document.getElementById('selectedPlanData').value = JSON.stringify({ nome, valor });
}

async function realizarLogin() {
    const idInput = document.getElementById('loginId').value;

    if (!idInput || isNaN(idInput)) {
        mostrarMsg("Por favor, digite um ID numérico válido.", "error");
        return;
    }

    try {
        const res = await fetch(`${API_URL}/Aluno/id/${idInput}`);
        if (res.ok) {
            const aluno = await res.json();
            loginComSucesso(aluno);
        } else {
            mostrarMsg("ID não encontrado. Verifique ou cadastre-se.", "error");
        }
    } catch (e) {
        mostrarMsg("Erro de conexão com o servidor.", "error");
    }
}

function loginComSucesso(aluno) {
    alunoLogadoId = aluno.id;
    document.getElementById('user-name').innerText = aluno.nome;
    
    document.getElementById('auth-screen').classList.add('hidden');
    document.getElementById('app-screen').classList.remove('hidden');
    
    carregarHistoricoCheckin();
    exibirDadosAluno(aluno);
}

function logout() {
    alunoLogadoId = null;
    dadosAlunoAtual = null;
    document.getElementById('auth-screen').classList.remove('hidden');
    document.getElementById('app-screen').classList.add('hidden');
    document.getElementById('loginId').value = '';
    mostrarMsg("", "");
    cancelarEdicao(); // Reseta formulário
}

// --- Lógica de Cadastro ---



async function realizarCadastro() {
    const nome = document.getElementById('novoNome').value;
    const email = document.getElementById('novoEmail').value;
    const telefone = document.getElementById('novoTelefone').value;
    const planDataJson = document.getElementById('selectedPlanData').value;

    if (!nome || !email || !telefone || !planDataJson) {
        mostrarMsg("Preencha todos os campos e escolha um plano.", "error");
        return;
    }

    const planData = JSON.parse(planDataJson);

    try {
        const resPlanos = await fetch(`${API_URL}/Plano`);
        const todosPlanos = await resPlanos.json();
        const planoBanco = todosPlanos.find(p => p.nome === planData.nome);

        if (!planoBanco) {
            mostrarMsg("Erro: Plano indisponível.", "error");
            return;
        }

        const novoAluno = {
            nome: nome,
            email: email,
            telefone: telefone,
            planoId: planoBanco.id
        };

        const resAluno = await fetch(`${API_URL}/Aluno`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(novoAluno)
        });

        if (resAluno.status === 201) {
            const alunoCriado = await resAluno.json();
            alert(`CADASTRO SUCESSO!\n\nSeu ID de acesso é: ${alunoCriado.id}\nGuarde este número para fazer login.`);
            
            toggleAuth('login');
            document.getElementById('loginId').value = alunoCriado.id;
            mostrarMsg("Use o ID acima para entrar.", "success");
        } else {
            mostrarMsg("Erro ao cadastrar.", "error");
        }

    } catch (e) {
        mostrarMsg("Erro de comunicação.", "error");
    }
}

function mostrarMsg(texto, tipo) {
    const div = document.getElementById('auth-msg');
    div.innerText = texto;
    div.className = tipo;
}

// --- Funções do Usuário Logado ---

function showSection(id) {
    document.querySelectorAll('main section').forEach(s => s.classList.add('hidden'));
    document.getElementById(id).classList.remove('hidden');
}

async function fazerCheckinAutomatico() {
    if (!alunoLogadoId) return;

    const res = await fetch(`${API_URL}/Checkin`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ alunoId: alunoLogadoId })
    });

    const msgDiv = document.getElementById('checkinMensagem');
    const data = await res.json();

    if (res.ok) {
        msgDiv.innerHTML = `<span class='success'>Check-in confirmado! (ID: ${data.checkin.id})</span>`;
        carregarHistoricoCheckin();
    } else {
        msgDiv.innerHTML = `<span class='error'>${typeof data === 'string' ? data : "Erro ou duplicado."}</span>`;
    }
}

async function carregarHistoricoCheckin() {
    if (!alunoLogadoId) return;
    const res = await fetch(`${API_URL}/Checkin/historico/${alunoLogadoId}`);
    const lista = document.getElementById('listaCheckins');
    lista.innerHTML = '';
    
    if (res.ok) {
        const checkins = await res.json();
        checkins.forEach(c => {
            lista.innerHTML += `<li>${new Date(c.dataHora).toLocaleString('pt-BR')}</li>`;
        });
    } else {
        lista.innerHTML = '<li>Nenhum check-in recente.</li>';
    }
}

// --- EXIBIÇÃO DE DADOS (Com busca manual do plano) ---
async function exibirDadosAluno(aluno) {
    dadosAlunoAtual = aluno; 
    const div = document.getElementById('dadosAlunoDisplay');
    
    // Busca o nome do plano manualmente, já que o backend pode enviar "Plano: null"
    let nomePlano = "Carregando...";
    
    if (aluno.plano) {
        nomePlano = aluno.plano.nome;
    } else if (aluno.planoId) {
        try {
            const resP = await fetch(`${API_URL}/Plano`);
            const listaPlanos = await resP.json();
            const planoEncontrado = listaPlanos.find(p => p.id === aluno.planoId);
            
            if (planoEncontrado) {
                nomePlano = planoEncontrado.nome;
            } else {
                nomePlano = "Plano não encontrado";
            }
        } catch(e) {
            nomePlano = "Erro ao carregar plano";
            console.error(e);
        }
    }

    div.innerHTML = `
        <div class="card-dados">
            <p><strong>ID de Acesso:</strong> ${aluno.id}</p>
            <p><strong>Nome:</strong> ${aluno.nome}</p>
            <p><strong>Email:</strong> ${aluno.email}</p>
            <p><strong>Telefone:</strong> ${aluno.telefone}</p>
            <hr>
            <p><strong>Plano Atual:</strong> ${nomePlano}</p>
        </div>
    `;
}

// --- FUNÇÃO DELETAR CONTA (Agora limpa tudo) ---
async function deletarContaFrontEnd() {
    if (!alunoLogadoId) return;

    const confirmacao = confirm("Tem certeza que deseja excluir sua conta? Essa ação apagará todo seu histórico e não pode ser desfeita.");
    
    if (!confirmacao) return;
    
    try {
        // 1. Chama a nova rota que limpa TODOS os check-ins de uma vez
        const resLimpeza = await fetch(`${API_URL}/Checkin/limpar-aluno/${alunoLogadoId}`, { 
            method: 'DELETE' 
        });

        // 2. Agora apaga o aluno
        const resAluno = await fetch(`${API_URL}/Aluno/${alunoLogadoId}`, { 
            method: 'DELETE' 
        });

        if (resAluno.ok || resAluno.status === 204) {
            alert("Conta excluída com sucesso.");
            logout();
        } else {
            let erroMsg = "Erro ao excluir conta.";
            try {
                const erroJson = await resAluno.json();
                if(erroJson.detail) erroMsg += "\n" + erroJson.detail;
            } catch(e){}
            
            alert(erroMsg);
        }
    } catch (e) {
        console.error(e);
        alert("Erro de conexão ao tentar excluir.");
    }
}

function abrirFormEdicao() {
    if (!dadosAlunoAtual) return;
    document.getElementById('editNome').value = dadosAlunoAtual.nome;
    document.getElementById('editEmail').value = dadosAlunoAtual.email;
    document.getElementById('editTelefone').value = dadosAlunoAtual.telefone;
    
    document.getElementById('dadosAlunoDisplay').classList.add('hidden');
    document.getElementById('acoesAluno').classList.add('hidden');
    document.getElementById('form-edicao').classList.remove('hidden');
}

function cancelarEdicao() {
    document.getElementById('form-edicao').classList.add('hidden');
    document.getElementById('dadosAlunoDisplay').classList.remove('hidden');
    document.getElementById('acoesAluno').classList.remove('hidden');
}

async function salvarEdicao() {
    const nome = document.getElementById('editNome').value;
    const email = document.getElementById('editEmail').value;
    const telefone = document.getElementById('editTelefone').value;

    if (!nome || !email || !telefone) {
        alert("Preencha todos os campos.");
        return;
    }

    const alunoAtualizado = {
        id: alunoLogadoId,
        nome: nome,
        email: email,
        telefone: telefone,
        planoId: dadosAlunoAtual.planoId // Mantém o ID do plano original
    };

    try {
        const res = await fetch(`${API_URL}/Aluno`, {
            method: 'PUT',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(alunoAtualizado)
        });

        if (res.ok) {
            alert("Dados atualizados com sucesso!");
            
            // Recarrega os dados para atualizar a tela
            const resGet = await fetch(`${API_URL}/Aluno/id/${alunoLogadoId}`);
            const alunoNovo = await resGet.json();
            
            exibirDadosAluno(alunoNovo);
            cancelarEdicao();
        } else {
            alert("Erro ao salvar.");
        }
    } catch (e) {
        console.error(e);
        alert("Erro de conexão.");
    }
}