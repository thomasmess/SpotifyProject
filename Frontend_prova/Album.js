    import { GetAllArtisti } from "./Artista.js";
    import { GetAllBrano } from "./Brano.js";
    import { GetAllGeneri } from "./Genere.js";
    const { ref } = Vue;  
    const TitoloAlbum=ref([]);
    const DataUscita=ref("");
    const Tipo=ref("");
    const AlbumIdArtista=ref([]);
    const AlbumIdGenere=ref([]);
    const AlbumIdBrano=ref([]);
    const album=ref([]);
    const addAlbumbool=ref(false);
        const GetAllAlbum = async () => {
                const response = await fetch('http://localhost:5154/api/Album/GetAllAlbum', {
                    method: 'GET',
                    headers: {
                        'Content-Type': 'application/json'
                    }
                });
                if(response.status === 200 && response.ok){
                    album.value = await response.json();
                    console.log(album.value);
                }else{
                    console.error('Error: ' + response.status);
                }
                console.log(response);
        }   
        GetAllAlbum();
        async function AddAlbum() {
            const response = await fetch('http://localhost:5154/api/Album/AddAlbum', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify({
                    titolo: TitoloAlbum.value,
                    data_uscita: DataUscita.value,
                    tipo: Tipo.value,
                    ids_artisti:AlbumIdArtista.value,
                    ids_genere:AlbumIdGenere.value,
                    ids_brani:AlbumIdBrano.value
                })
            });
        
            if(response.status === 200 && response.ok){
                const body = await response.json();
                console.log(body);
        
            } else {
                console.error('Error: ' + response.status);
            }
        
            addAlbumbool.value = false;
            TitoloAlbum.value = "";
            DataUscita.value = "";
            Tipo.value = "";
            AlbumIdArtista.value=[];
            AlbumIdGenere.value=[];
            AlbumIdBrano.value=[];
            await GetAllArtisti();
            await GetAllBrano();
            await GetAllGeneri();
            await GetAllAlbum();
        }
        export{
            album,
            addAlbumbool,
            TitoloAlbum,
            DataUscita,
            Tipo,
            AlbumIdArtista,
            AlbumIdBrano,
            AlbumIdGenere,
            GetAllAlbum,
            AddAlbum
            
        }