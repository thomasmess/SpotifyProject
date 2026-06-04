const { ref } = Vue;
const addArtistbool = ref(false);

const NomeArtista = ref("");
const DataNascita = ref("");
const Nazionalita = ref("");
const artista = ref([]);

async function GetAllArtisti() {

    const response = await fetch('http://localhost:5154/api/Artista/GetAllArtisti', {
        method: 'GET',
        headers: {
            'Content-Type': 'application/json'
        }
    });
    if(response.status === 200 && response.ok){
        artista.value = await response.json();
        console.log(artista.value);
    } 
    else {
        console.error('Error: ' + response.status);
    }
    console.log(response);
}
GetAllArtisti();

async function AddArtista() {

    const response = await fetch('http://localhost:5154/api/Artista/AddArtista', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({

            nome_artista: NomeArtista.value,
            data_nascita: DataNascita.value,
            nazionalita: Nazionalita.value,

        })
    });

    if(response.status === 200 && response.ok){
        const body = await response.json();
        console.log(body);

    } else {
        console.error('Error: ' + response.status);
    }

    addArtistbool.value = false;
    NomeArtista.value = "";
    DataNascita.value = "";
    Nazionalita.value = "";
    GetAllArtisti();
}

      

export {

    addArtistbool,
    NomeArtista,
    DataNascita,
    Nazionalita,
    artista,
    GetAllArtisti,
    AddArtista

};