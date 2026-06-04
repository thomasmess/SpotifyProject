   
   
const { ref } = Vue;  
const TitoloBrano = ref("");
const Durata = ref("");
const Lingua = ref("");
const TracciaNumero = ref();
const BranoIdArtista = ref("");
const BranoIdGenere = ref("");
const addBranobool = ref(false);
const brano=ref([]);
        const GetAllBrano = async () => {
                const response = await fetch('http://localhost:5154/api/Brano/GetAllBrano', {
                    method: 'GET',
                    headers: {
                        'Content-Type': 'application/json'
                    }
                });
                if(response.status === 200 && response.ok){
                    brano.value = await response.json();
                    console.log(brano.value);
                }else{
                    console.error('Error: ' + response.status);
                }
                console.log(response);
        }   

        GetAllBrano();

async function AddBrano() {
    console.log(BranoIdArtista.value);
    console.log(BranoIdGenere.value);

    const response = await fetch('http://localhost:5154/api/Brano/AddBrano', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({
            titolo_brano: TitoloBrano.value,
            durata: Durata.value,
            lingua: Lingua.value,
            traccia_numero: TracciaNumero.value,
            id_artista: BranoIdArtista.value,
            id_genere: BranoIdGenere.value,
        })
    });

    if (response.ok) {
        const body = await response.json();
        console.log(body);
    } else {
        console.error('Error: ' + response.status);
    }

    addBranobool.value = false;
    TitoloBrano.value = "";
    Durata.value = "";
    Lingua.value = "";
    TracciaNumero.value = "";
    BranoIdArtista.value = "";
    BranoIdGenere.value = "";

    GetAllBrano();
}
export{
    brano,
    TitoloBrano,
    TracciaNumero,
    Lingua,
    Durata,
    BranoIdGenere,
    BranoIdArtista,
    addBranobool,
    GetAllBrano,
    AddBrano
}