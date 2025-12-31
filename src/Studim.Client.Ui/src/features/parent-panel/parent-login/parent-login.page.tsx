import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { Mail, ArrowRight } from 'lucide-react';
import { Button } from '../../../shared/button';
import { Input } from '../../../shared/input';
import { Label } from '../../../shared/label';
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from '../../../shared/card';

export function ParentLoginPage() {
  const [email, setEmail] = useState('');
  const [otpSent, setOtpSent] = useState(false);
  const [otp, setOtp] = useState('');
  const navigate = useNavigate();

  const handleSendOtp = () => {
    // In a real app, this would send OTP to email
    setOtpSent(true);
  };

  const handleVerifyOtp = () => {
    // In a real app, this would verify the OTP
    navigate('/parent/checklist');
  };

  return (
    <div className="min-h-screen bg-[#F4F5F7] flex items-center justify-center p-4">
      <Card className="w-full max-w-md bg-white border-[#DFE1E6]">
        <CardHeader className="text-center">
          <div className="mb-4">
            <h1 className="text-3xl text-[#0052CC]">Studim</h1>
          </div>
          <CardTitle className="text-xl text-[#172B4D]">
            Портал для батьків
          </CardTitle>
          <CardDescription className="text-[#5E6C84]">
            Увійдіть за допомогою email для доступу до документів вашого студента
          </CardDescription>
        </CardHeader>
        <CardContent>
          {!otpSent ? (
            <div className="space-y-4">
              <div>
                <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                  Email
                </Label>
                <Input
                  type="email"
                  placeholder="ваш.email@example.com"
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                  className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] focus:bg-white focus:border-[#0052CC]"
                />
              </div>
              <Button
                onClick={handleSendOtp}
                disabled={!email.includes('@')}
                className="w-full bg-[#0052CC] hover:bg-[#0747A6] text-white disabled:opacity-50"
              >
                <Mail className="w-4 h-4 mr-2" />
                Отримати код підтвердження
              </Button>
              <div className="text-xs text-[#5E6C84] text-center">
                Ми відправимо одноразовий код на вашу електронну пошту
              </div>
            </div>
          ) : (
            <div className="space-y-4">
              <div className="p-3 bg-[#E3FCEF] border border-[#57D9A3] rounded-md">
                <p className="text-sm text-[#006644]">
                  Код підтвердження відправлено на {email}
                </p>
              </div>
              <div>
                <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                  Код з email
                </Label>
                <Input
                  type="text"
                  placeholder="000000"
                  value={otp}
                  onChange={(e) => setOtp(e.target.value)}
                  className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] text-center text-lg tracking-widest focus:bg-white focus:border-[#0052CC]"
                  maxLength={6}
                />
              </div>
              <Button
                onClick={handleVerifyOtp}
                disabled={otp.length < 6}
                className="w-full bg-[#0052CC] hover:bg-[#0747A6] text-white disabled:opacity-50"
              >
                Увійти
                <ArrowRight className="w-4 h-4 ml-2" />
              </Button>
              <button
                onClick={() => setOtpSent(false)}
                className="w-full text-sm text-[#0052CC] hover:underline"
              >
                Використати інший email
              </button>
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  );
}
