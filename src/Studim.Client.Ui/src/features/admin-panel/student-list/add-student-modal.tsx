import { useState } from 'react';
import { X, Mail, Loader2 } from 'lucide-react';
import { Button } from '../../../shared/button';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogDescription, DialogFooter } from '../../../shared/dialog';
import { Input } from '../../../shared/input';
import { useCreateInvitation } from '../../../shared/api/invitations';

interface AddStudentModalProps {
  open: boolean;
  onClose: () => void;
  onSuccess?: () => void;
}

export function AddStudentModal({ open, onClose, onSuccess }: AddStudentModalProps) {
  const [email, setEmail] = useState('');
  const [error, setError] = useState('');

  const createInvitation = useCreateInvitation();

  const validateEmail = (email: string) => {
    const re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return re.test(email);
  };

  const handleSubmit = async () => {
    if (!email.trim()) {
      setError('Email обов\'язковий');
      return;
    }

    if (!validateEmail(email)) {
      setError('Будь ласка, введіть дійсну адресу електронної пошти');
      return;
    }

    try {
      await createInvitation.mutateAsync({ email, role: 1 });
      setEmail('');
      setError('');
      onSuccess?.();
      onClose();
    } catch (err) {
      if (err instanceof Error) {
        // Handle specific API errors
        if (err.message.includes('already')) {
          setError('Цей email вже використовується або має активне запрошення');
        } else {
          setError(err.message || 'Не вдалося створити запрошення');
        }
      } else {
        setError('Не вдалося створити запрошення');
      }
    }
  };

  const handleClose = () => {
    if (createInvitation.isPending) return; // Prevent closing while submitting
    setEmail('');
    setError('');
    createInvitation.reset();
    onClose();
  };

  return (
    <Dialog open={open} onOpenChange={handleClose}>
      <DialogContent className="bg-white border border-[#DFE1E6] max-w-md">
        <DialogHeader>
          <DialogTitle className="text-[#172B4D] text-lg">Додати нового студента</DialogTitle>
          <DialogDescription className="text-[#5E6C84] text-sm mt-1">
            Введіть адресу електронної пошти студента. Вони отримають запрошення для заповнення свого профілю.
          </DialogDescription>
        </DialogHeader>

        <div className="py-4">
          <label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
            Email студента
          </label>
          <div className="relative">
            <Mail className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-[#5E6C84]" />
            <Input
              type="email"
              placeholder="student@example.com"
              value={email}
              onChange={(e) => {
                setEmail(e.target.value);
                setError('');
              }}
              onKeyDown={(e) => {
                if (e.key === 'Enter') {
                  handleSubmit();
                }
              }}
              className="pl-10 bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] placeholder-[#5E6C84] focus:bg-white focus:border-[#0052CC]"
            />
          </div>
          {error && (
            <p className="text-[#DE350B] text-xs mt-2">{error}</p>
          )}
        </div>

        <DialogFooter>
          <Button
            variant="outline"
            onClick={handleClose}
            disabled={createInvitation.isPending}
            className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7]"
          >
            Скасувати
          </Button>
          <Button
            onClick={handleSubmit}
            disabled={createInvitation.isPending}
            className="bg-[#0052CC] hover:bg-[#0747A6] text-white"
          >
            {createInvitation.isPending ? (
              <>
                <Loader2 className="w-4 h-4 mr-2 animate-spin" />
                Надсилання...
              </>
            ) : (
              'Додати студента'
            )}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}