
async function GetAllArtisti(Prefer) {

    const response = await fetch(`/api/Artista/GetAllArtisti?Prefer=${Prefer}`, {
        method: 'GET',
        headers: {
            'Accept': 'application/json'
        }
    });

    if (response.status==200) {
        return await response.json();
    } else {
        console.error('Error: ' + response.status);
        return [];
    }
}
async function GetAllAlbum(Prefer) {
    const response = await fetch(`/api/Album/GetAllAlbum?Prefer=${Prefer}`, {
        method: 'GET',
        headers: {
            'Accept': 'application/json'
        }
    });
    if(response.status === 200 ){
            return await response.json();
    
    }else{
        console.error('Error: ' + response.status);
        return [];
    }
}   
async function GetAllBrano(Prefer) {
    const response = await fetch(`/api/Brano/GetAllBrano?Prefer=${Prefer}`, {
        method: 'GET',
        headers: {
            'Accept': 'application/json'
        }
                });
                if(response.status === 200){
                     return await response.json();
                }else{
                    console.error('Error: ' + response.status);
                    return [];
                }
}  
async function GetAllGeneri(Prefer) {

        const response = await fetch(`/api/Genere/GetAllGeneri?Prefer=${Prefer}`, {
            method: 'GET',
            headers: {
                'Accept': 'application/json'
            }
        });

        if(response.status === 200){
            return await response.json();
        } else {
            console.error('Error: ' + response.status);
            return [];
        }
}


export {GetAllArtisti, GetAllAlbum, GetAllBrano, GetAllGeneri};
