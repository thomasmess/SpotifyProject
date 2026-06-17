 import { jwtDecode } from "jwt-decode";


export async function GetAllArtisti() {
    const response = await fetchConAuth('/api/Artista/GetAllArtisti', { 
        method: 'GET' 
    });
    if (!response) 
        return null; 
    if (response.status === 200) 
        return await response.json();
    else return null;
}

export async function GetAllAlbum() {
    const response = await fetchConAuth('/api/Album/GetAllAlbum', { 
        method: 'GET' 
    });
    if (!response) 
        return null;
    if (response.status === 200) 
        return await response.json();
    else return null;
}

export async function GetAllBrano() {
    const response = await fetchConAuth('/api/Brano/GetAllBrano', { 
        method: 'GET' 
    });
    if (!response) 
        return null;
    if (response.status === 200) 
        return await response.json();
    else return null;
}

export async function GetAllGeneri() {
    const response = await fetchConAuth('/api/Genere/GetAllGeneri', { 
        method: 'GET' 
    });
    if (!response) 
        return null;
    if (response.status === 200) 
        return await response.json();
    else return null;
}
async function TryRefresh() {
    const refreshToken = localStorage.getItem('refreshToken');
    if (!refreshToken) 
            return false;
    const response = await fetch('/api/Utente/Refresh', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'Accept': 'application/json'
        },
        body: JSON.stringify(refreshToken)
    });
    if (response.ok) {
        const data = await response.json();
        localStorage.setItem('jwtToken', data.accessToken);
        localStorage.setItem('refreshToken', data.refreshToken);
        return true;
    } else {
        localStorage.removeItem('jwtToken');
        localStorage.removeItem('refreshToken');
        return false;
    }
}

export async function TokenValido() {
    const jwt = localStorage.getItem('jwtToken');
    if (!jwt) 
        return false;
    const decoded = jwtDecode(jwt);
    const scaduto = new Date(decoded.exp * 1000) < new Date();
    if (!scaduto) 
        return true; 
    console.warn("Access token scaduto, provo il refresh...");
    return await TryRefresh();
}

export async function fetchConAuth(url, options = {}) {
    const valido = await TokenValido();
    if (!valido) 
        return null;
    
    const jwt = localStorage.getItem('jwtToken');

    const response = await fetch(url, {
        ...options,
        headers: {
            'Content-Type': 'application/json',
            'Accept': 'application/json',
            'Authorization': `Bearer ${jwt}`,
            ...options.headers
        }
    });
    return response;
}

