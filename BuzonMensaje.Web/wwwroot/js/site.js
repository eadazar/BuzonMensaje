// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

$(document).on('click', '.btnDetalles', function () {
    var id = $(this).data('id'); // Suponiendo que tienes un data-id en el botón
    $.get('/Bandeja/ObtenerDetalleMensaje/' + id, function (data) {
        $('#modalContent').html(data);
        $('#myModal').modal('show');
    });
});

$(document).on('click', '.btnCerrar', function () {
    $('#myModal').modal('hide');

    //$.get('/Bandeja/Index', function (data) {
    //    $('#myModal').modal('hide');
    //});
});

$(document).on('click', '.btnGuardarCambioClave', function () {
    var key = CryptoJS.enc.Utf8.parse("8uZon.2@zas3gur0");
    var iv = CryptoJS.enc.Utf8.parse('8uZon.2@zas3gur0');

    // Clave actual
    var data = document.getElementById('passwordActual').value;
    var encrypted = CryptoJS.AES.encrypt(data, key, { iv: iv }).toString();
    document.getElementById('encryptedPasswordActual').value = encrypted;

    // Nueva clave
    data = document.getElementById('passwordNuevo1').value;
    encrypted = CryptoJS.AES.encrypt(data, key, { iv: iv }).toString();
    document.getElementById('encryptedPasswordNuevo1').value = encrypted;

    // Confirmación de clave
    data = document.getElementById('passwordNuevo2').value;
    encrypted = CryptoJS.AES.encrypt(data, key, { iv: iv }).toString();
    document.getElementById('encryptedPasswordNuevo2').value = encrypted;
});

document.getElementById('frmValidado').onsubmit = function () {
    var data = document.getElementById('password').value;

    // Clave de cifrado
    var key = CryptoJS.enc.Utf8.parse("8uZon.2@zas3gur0");
    var iv = CryptoJS.enc.Utf8.parse('8uZon.2@zas3gur0');

    var encrypted = CryptoJS.AES.encrypt(data, key, { iv: iv }).toString();

    // Asignar el dato cifrado al campo oculto
    document.getElementById('encryptedPassword').value = encrypted;
};
