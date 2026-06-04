const { ref } = Vue;
const genere = ref([]);

const addGenerebool = ref(false);

const NomeGenere = ref("");

    async function GetAllGeneri() {

        const response = await fetch('http://localhost:5154/api/Genere/GetAllGeneri', {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json'
            }
        });

        if(response.status === 200 && response.ok){
            genere.value = await response.json();
            console.log(genere.value);
        } else {
            console.error('Error: ' + response.status);
        }
        console.log(response);
    }
    GetAllGeneri();

    async function AddGenere() {

        const response = await fetch('http://localhost:5154/api/Genere/AddGenere', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                nome_genere: NomeGenere.value,
                
            })
        });

        if(response.status === 200 && response.ok){
            const body = await response.json();
            console.log(body);

        } else {
            console.error('Error: ' + response.status);
        }

        addGenerebool.value = false;
        NomeGenere.value = "";
        GetAllGeneri();
    }

export {

    genere,
    NomeGenere,
    addGenerebool,
    GetAllGeneri,
    AddGenere

};