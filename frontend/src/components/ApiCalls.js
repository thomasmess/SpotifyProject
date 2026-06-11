 const jwt = localStorage.getItem('jwtToken');

async function GetAllArtisti() {
   
    const response = await fetch(`/api/Artista/GetAllArtisti`, {
        method: 'GET',
        headers: {
            'Authorization': `Bearer ${jwt}`,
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
async function GetAllAlbum() {
  
    const response = await fetch(`/api/Album/GetAllAlbum`, {
        method: 'GET',
        headers: {
            'Authorization': `Bearer ${jwt}`,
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
async function GetAllBrano() {
   
    const response = await fetch(`/api/Brano/GetAllBrano`, {
        method: 'GET',
        headers: {
            'Authorization': `Bearer ${jwt}`,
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
async function GetAllGeneri() {
   
        const response = await fetch(`/api/Genere/GetAllGeneri`, {
            method: 'GET',
            headers: {
                'Authorization': `Bearer ${jwt}`,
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
