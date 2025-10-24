// global helpers
window.PC = {
  onlyDigits: function (e) {
    e.target.value = (e.target.value||'').replace(/\D/g,'');
  },
  next: function(url){ window.location.href = url; }
};

window.cerrarSesion = function () {
    var f = document.getElementById('logoutForm');
    if (f) {
        f.submit();
    } else {
        console.error('logoutForm no encontrado.');
    }
};