

const { createApp, ref } = Vue;
        
        import {AddArtista, GetAllArtisti, NomeArtista,Nazionalita,DataNascita,addArtistbool,artista} from './Artista.js';
        import { GetAllGeneri,genere,NomeGenere,AddGenere,addGenerebool } from "./Genere.js";
        import{ TitoloBrano,TracciaNumero,Lingua,Durata,BranoIdGenere,BranoIdArtista,addBranobool,GetAllBrano,AddBrano,brano} from "./Brano.js"
        import{addAlbumbool,TitoloAlbum,DataUscita, Tipo, AlbumIdArtista, AlbumIdBrano, AlbumIdGenere, GetAllAlbum, AddAlbum,album} from "./Album.js"
createApp({
    setup(){

        const createmenubool = ref();
        createmenubool.value=false;
        const open = ref();
        open.value=false;
        const open2 = ref();
        open2.value=false;
        const open3 = ref();
        open3.value=false;
        const librarybool = ref();
        librarybool.value=false;

        return{
            album,
            TitoloAlbum,
            addAlbumbool,
            DataUscita,
            Tipo,
            AlbumIdArtista,
            AlbumIdBrano,
            AlbumIdGenere,
            TitoloBrano,
            TracciaNumero,
            Lingua,
            Durata,
            brano,
            BranoIdGenere,
            BranoIdArtista,
            artista,
            addBranobool,
            NomeArtista,
            Nazionalita,
            DataNascita,
            NomeGenere,
            genere,
            addArtistbool,
            createmenubool,
            addGenerebool,
            open,
            open2,
            open3,
            librarybool,
            GetAllAlbum,
            AddAlbum,
            GetAllArtisti,
            AddArtista,
            GetAllGeneri,
            AddGenere,
            GetAllBrano,
            AddBrano
        }
    }
}).mount('#app');
